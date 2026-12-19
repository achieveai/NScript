const { chromium } = require('playwright');
const http = require('http');
const fs = require('fs');
const path = require('path');

const MIME = {
  '.html': 'text/html', '.htm': 'text/html', '.js': 'application/javascript',
  '.css': 'text/css', '.json': 'application/json', '.png': 'image/png', '.svg': 'image/svg+xml'
};

let _server;

// Start a static file server on the given port (0 = OS picks a free port).
// Returns the base URL, e.g. "http://localhost:54321".
function startServer(port) {
  return new Promise((resolve, reject) => {
    const root = __dirname;
    _server = http.createServer((req, res) => {
      const filePath = path.join(root, req.url === '/' ? 'TodoApp.htm' : decodeURIComponent(req.url));
      const ext = path.extname(filePath).toLowerCase();
      fs.readFile(filePath, (err, data) => {
        if (err) { res.writeHead(404); res.end('Not found'); return; }
        res.writeHead(200, { 'Content-Type': MIME[ext] || 'application/octet-stream' });
        res.end(data);
      });
    });
    _server.listen(parseInt(port) || 0, () => {
      const addr = _server.address();
      resolve(`http://localhost:${addr.port}`);
    });
    _server.on('error', reject);
  });
}

// CSS class name mapping for suffixed/minified names.
// The NScript compiler appends _XY suffixes to CSS class names in debug mode
// (and fully minifies in release). This helper reads the generated <style>
// element to build a map from original names to their suffixed versions,
// so E2E selectors stay readable while matching actual DOM classes.
async function buildClassMap(page) {
  return await page.evaluate(() => {
    const map = {};
    const styles = document.querySelectorAll('style');
    for (const style of styles) {
      const text = style.textContent;
      const re = /\.([a-z][\w-]*?_[a-zA-Z0-9]+)/g;
      let m;
      while ((m = re.exec(text)) !== null) {
        const full = m[1];
        const lastUnderscore = full.lastIndexOf('_');
        const original = full.substring(0, lastUnderscore);
        if (!map[original]) map[original] = full;
      }
    }
    return map;
  });
}

function sel(classMap, selector) {
  return selector.replace(/\.([a-z][\w-]+)/g, (match, name) => {
    return '.' + (classMap[name] || name);
  });
}


(async () => {
  // Dynamic port: use E2E_PORT env var, CLI arg, or find a free port
  const PORT = process.env.E2E_PORT || process.argv[2] || 0;
  const BASE_URL = await startServer(PORT);
  console.log(`=== To Do App E2E Tests (${BASE_URL}) ===\n`);

  // A missing browser must say so: the pre-commit hook shows only "  FAIL:" lines (#262).
  let browser;
  try {
    browser = await chromium.launch({ headless: true });
  } catch (err) {
    console.log(`  FAIL: browser launch: ${String(err.message).split('\n')[0]}`);
    console.log('  FAIL: browser launch: install it with: npx playwright install chromium');
    // exitCode, not exit(): a backed-up stdout pipe must still drain both lines.
    process.exitCode = 2;
    if (_server) _server.close();
    return;
  }
  const results = { passed: 0, failed: 0, tests: [] };

  // Optional substring filter: E2E_FILTER=BATCH node e2e-todo-tests.js
  const FILTER = process.env.E2E_FILTER || '';

  async function runTest(name, fn) {
    if (FILTER && !name.includes(FILTER)) return;
    const context = await browser.newContext();
    const page = await context.newPage();
    try {
      // Clear IndexedDB before each test so the app always starts from sample data
      await page.goto(BASE_URL + '/TodoApp.htm', { waitUntil: 'domcontentloaded' });
      await page.evaluate(() => {
        return new Promise((resolve) => {
          var req = indexedDB.deleteDatabase('TodoAppDb');
          req.onsuccess = function() { resolve(); };
          req.onerror = function() { resolve(); };
          req.onblocked = function() { resolve(); };
        });
      });
      // Reload after DB clear so the app re-initialises with sample data
      await page.goto(BASE_URL + '/TodoApp.htm', { waitUntil: 'domcontentloaded' });
      // Wait for the generated <style> element to be injected by TodoApp.js
      await page.waitForFunction(() => {
        const styles = document.querySelectorAll('style');
        return Array.from(styles).some(s => s.textContent.includes('_'));
      }, { timeout: 10000 });
      // Build CSS class map and create selector helper
      const _classMap = await buildClassMap(page);
      const s = (selector) => sel(_classMap, selector);
      // Wait for app to render
      await page.waitForSelector(s('.folder-item'), { timeout: 10000 });
      await waitForSelectorCount(page, s('.todo-item'));

      await fn(page, s);
      results.passed++;
      results.tests.push({ name, status: 'PASS' });
      console.log('  PASS: ' + name);
    } catch (err) {
      results.failed++;
      results.tests.push({ name, status: 'FAIL', error: err.message });
      console.log('  FAIL: ' + name);
      console.log('    ' + err.message);
    } finally {
      await context.close();
    }
  }

  function assert(condition, message) {
    if (!condition) throw new Error('Assertion failed: ' + message);
  }

  async function getPersistedTodos(page) {
    return await page.evaluate(() => new Promise(resolve => {
      const openRequest = indexedDB.open('TodoAppDb', 1);
      openRequest.onsuccess = () => {
        const db = openRequest.result;
        const tx = db.transaction('todos', 'readonly');
        const store = tx.objectStore('todos');
        const getAllRequest = store.getAll();
        getAllRequest.onsuccess = () => resolve(getAllRequest.result || []);
        getAllRequest.onerror = () => resolve([]);
      };
      openRequest.onerror = () => resolve([]);
    }));
  }

  async function waitForSelectorCount(page, selector, minCount = 1, timeout = 10000) {
    const deadline = Date.now() + timeout;
    while (Date.now() < deadline) {
      const count = await page.$$eval(selector, els => els.length);
      if (count >= minCount) {
        return;
      }

      await new Promise(resolve => setTimeout(resolve, 100));
    }

    throw new Error('Timed out waiting for selector "' + selector + '" to reach count ' + minCount);
  }

  async function waitForPersistedSubtask(page, todoTitle, subtaskTitle, timeout = 10000) {
    const deadline = Date.now() + timeout;
    while (Date.now() < deadline) {
      const todos = await getPersistedTodos(page);
      const todo = todos.find(item => item && item.Title === todoTitle);
      const hasPersistedSubtask = !!todo &&
        Array.isArray(todo.SubTasks) &&
        todo.SubTasks.some(item => item && item.Title === subtaskTitle);
      if (hasPersistedSubtask) {
        return;
      }

      await new Promise(resolve => setTimeout(resolve, 100));
    }

    throw new Error('Timed out waiting for IndexedDB to persist subtask "' + subtaskTitle + '" for todo "' + todoTitle + '"');
  }

  // Polls IndexedDB until every todo satisfies the predicate. Writes are
  // asynchronous, so a reload issued straight after a click can race them.
  async function waitForPersistedTodos(page, predicate, label, timeout = 10000) {
    const deadline = Date.now() + timeout;
    while (Date.now() < deadline) {
      const todos = await getPersistedTodos(page);
      if (todos.length > 0 && todos.every(predicate)) {
        return;
      }
      await new Promise(resolve => setTimeout(resolve, 100));
    }
    throw new Error('Timed out waiting for IndexedDB: ' + label);
  }

  // Waits until the star of the pending row at `index` has (or lacks) the
  // important class. Rows are re-rendered after a save, so callers must not
  // wait on a handle captured before the click.
  async function waitForStarClass(page, s, index, important, timeout = 10000) {
    await page.waitForFunction(({ item, star, important, index, want }) => {
      const rows = document.querySelectorAll(item);
      const el = rows[index] && rows[index].querySelector(star);
      return !!el && el.className.includes(important) === want;
    }, { item: s('.todo-item'), star: s('.star'), important: s('.important').slice(1), index, want: important }, { timeout });
  }

  async function waitForDetailPane(page, s, timeout = 10000) {
    await page.waitForSelector(s('.pane-right:not(.collapsed)'), { timeout });
    await page.waitForSelector(s('.detail-title-input'), { timeout });
  }

  async function waitForTodoCount(page, s, expectedCount, timeout = 10000) {
    await page.waitForFunction(({ selector, expectedCount }) => {
      return document.querySelectorAll(selector).length === expectedCount;
    }, { selector: s('.todo-item'), expectedCount }, { timeout });
  }

  async function waitForTodoTitle(page, s, title, timeout = 10000) {
    await page.waitForFunction(({ selector, title }) => {
      return Array.from(document.querySelectorAll(selector)).some(el => (el.textContent || '').includes(title));
    }, { selector: s('.todo-title'), title }, { timeout });
  }

  async function waitForClassState(page, selector, requiredClass, shouldContain = true, timeout = 10000) {
    await page.waitForFunction(({ selector, requiredClass, shouldContain }) => {
      const element = document.querySelector(selector);
      if (!element) {
        return false;
      }

      const hasClass = (element.className || '').includes(requiredClass);
      return shouldContain ? hasClass : !hasClass;
    }, { selector, requiredClass, shouldContain }, { timeout });
  }

  async function waitForFolderHeader(page, s, expectedName, timeout = 10000) {
    await page.waitForFunction(
      ({ selector, name }) => {
        const el = document.querySelector(selector);
        return el && el.textContent.trim() === name;
      },
      { selector: s('.current-folder-name'), name: expectedName },
      { timeout }
    );
  }

  async function waitForCallContext(page, timeout = 10000) {
    await page.waitForFunction(
      () => {
        const ctx = window.__callContext ? window.__callContext.getCurrent() : null;
        return ctx !== null;
      },
      { timeout }
    );
  }

  async function waitForNewCallContext(page, oldTraceId, timeout = 10000) {
    await page.waitForFunction(
      (oldId) => {
        const ctx = window.__callContext ? window.__callContext.getCurrent() : null;
        return ctx !== null && ctx.traceId !== oldId;
      },
      oldTraceId,
      { timeout }
    );
  }

  // ─── LAYOUT TESTS ───────────────────────────────────────────────────────────

  await runTest('App renders with layout', async (page, s) => {
    const app = await page.$('#app');
    assert(app, 'app container should exist');

    const generatedStyles = await page.$$eval('style', styles =>
      styles.filter(style => style.textContent.includes('font-family:inherit')).length);
    assert(generatedStyles === 1,
      'AppShell.css should be installed exactly once, got ' + generatedStyles);

    const leftPane = await page.$('[class*="pane-left"]');
    assert(leftPane, 'Left pane should exist');
    const leftWidth = await page.$eval(s('.pane-left'), el => getComputedStyle(el).width);
    assert(leftWidth === '280px', 'Left pane should use its generated CSS, got ' + leftWidth);

    const centerPane = await page.$(s('.pane-center'));
    assert(centerPane, 'Center pane should exist');
  });

  await runTest('System folders render', async (page, s) => {
    const folders = await page.$$(s('.folder-item'));
    assert(folders.length >= 4, 'Should have at least 4 system folders, got ' + folders.length);

    const folderNames = await page.$$eval(s('.folder-name'), els => els.map(e => e.textContent));
    assert(folderNames.includes('My Day'), 'Should have My Day folder');
    assert(folderNames.includes('Important'), 'Should have Important folder');
    assert(folderNames.includes('Planned'), 'Should have Planned folder');
    assert(folderNames.includes('Tasks'), 'Should have Tasks folder');
  });

  await runTest('Sample todos render', async (page, s) => {
    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 1, 'Should have at least 1 todo item, got ' + todos.length);

    const titles = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(titles.some(t => t.includes('Buy groceries')), 'Should have "Buy groceries" todo');
  });

  await runTest('Folder name displays in center header', async (page, s) => {
    const folderName = await page.$eval(s('.current-folder-name'), el => el.textContent);
    assert(folderName === 'Tasks', 'Center header should show Tasks, got: ' + folderName);
  });

  // ─── INTERACTION TESTS ──────────────────────────────────────────────────────

  await runTest('Click todo triggers selection', async (page, s) => {
    // Click first todo item
    const todoItem = await page.$(s('.todo-item'));
    assert(todoItem, 'Should have a todo to click');
    await todoItem.click();
    await waitForDetailPane(page, s);

    // Verify right pane exists (may already be open, or opens after click)
    const rightPane = await page.$(s('.pane-right'));
    assert(rightPane, 'Right pane should exist after clicking a todo');
  });

  await runTest('Add a task creates new todo', async (page, s) => {
    const initialCount = (await page.$$(s('.todo-item'))).length;

    const input = await page.$(s('.add-task-input'));
    assert(input, 'Add task input should exist');
    await input.fill('Test new task');
    await input.press('Enter');
    await waitForTodoCount(page, s, initialCount + 1);
    await waitForTodoTitle(page, s, 'Test new task');

    const newCount = (await page.$$(s('.todo-item'))).length;
    assert(newCount === initialCount + 1, 'Todo count should increase by 1, was ' + initialCount + ' now ' + newCount);

    // Verify the title is correct
    const titles = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(titles.includes('Test new task'), 'New todo should have the typed title');
  });

  await runTest('Detail pane shows todo title', async (page, s) => {
    // Click a todo to open detail pane
    const todoItem = await page.$(s('.todo-item'));
    assert(todoItem, 'Should have a todo');
    await todoItem.click();
    await waitForDetailPane(page, s);

    // Verify right pane is visible (not collapsed)
    const pane = await page.$(s('.pane-right:not(.collapsed)'));
    assert(pane, 'Right pane should be visible after clicking todo');

    // Verify the detail title input shows the todo name
    const title = await page.$eval(s('.detail-title-input'), el => el.value);
    assert(title === 'Buy groceries', 'Detail title input should show todo name, got: ' + title);
  });

  await runTest('Edit todo title in detail pane syncs to list', async (page, s) => {
    // Click first todo to open detail pane
    const todoItem = await page.$(s('.todo-item'));
    assert(todoItem, 'Should have a todo');
    await todoItem.click();
    await waitForDetailPane(page, s);

    // Clear the detail title input and type a new name
    const input = await page.$(s('.detail-title-input'));
    assert(input, 'Detail title input should exist');
    await input.fill('Renamed task');
    // Trigger onchange by pressing Tab (moves focus away)
    await input.press('Tab');
    await waitForTodoTitle(page, s, 'Renamed task');

    // Verify the todo list reflects the new title
    const titles = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(titles.includes('Renamed task'), 'Todo list should show renamed title, got: ' + titles.join(', '));
  });

  await runTest('Add subtask via detail pane input', async (page, s) => {
    // Click first todo to open detail pane
    const todoItem = await page.$(s('.todo-item'));
    assert(todoItem, 'Should have a todo');
    await todoItem.click();
    await waitForDetailPane(page, s);

    // Type in the add-step input and press Enter
    const addInput = await page.$(s('.add-step-input'));
    assert(addInput, 'Add step input should exist');
    await addInput.fill('My test step');
    await addInput.press('Enter');
    await waitForSelectorCount(page, s('.subtask-item'));

    // Verify a subtask appeared
    const subtasks = await page.$$(s('.subtask-item'));
    assert(subtasks.length >= 1, 'Should have at least 1 subtask after Enter, got ' + subtasks.length);
  });

  // ─── BUG-013: SELECTION HIGHLIGHT ────────────────────────────────────────────

  await runTest('BUG-013: Selected todo gets highlight class', async (page, s) => {
    const firstTodo = await page.$(s('.todo-item'));
    assert(firstTodo, 'Should have a todo');

    // Before click: no "selected" class
    const classBefore = await firstTodo.evaluate(el => el.className);
    assert(!classBefore.includes('selected'), 'Should not be selected initially, got: ' + classBefore);

    await firstTodo.click();
    await waitForClassState(page, s('.todo-item'), 'selected', true);

    // After click: should have "selected" class
    const classAfter = await firstTodo.evaluate(el => el.className);
    assert(classAfter.includes('selected'), 'Should have selected class after click, got: ' + classAfter);
  });

  await runTest('BUG-013: Selecting a different todo moves highlight', async (page, s) => {
    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 2, 'Need at least 2 todos');

    await todos[0].click();
    await waitForClassState(page, s('.todo-item'), 'selected', true);
    const class1 = await todos[0].evaluate(el => el.className);
    assert(class1.includes('selected'), 'First todo should be selected');

    await todos[1].click();
    await page.waitForFunction(({ selector }) => {
      const items = document.querySelectorAll(selector);
      return items.length >= 2 &&
        !items[0].className.includes('selected') &&
        items[1].className.includes('selected');
    }, { selector: s('.todo-item') }, { timeout: 10000 });
    const class1After = await todos[0].evaluate(el => el.className);
    const class2After = await todos[1].evaluate(el => el.className);
    assert(!class1After.includes('selected'), 'First todo should lose selected');
    assert(class2After.includes('selected'), 'Second todo should gain selected');
  });

  // ─── BUG-014: SUBTASK EDITING ──────────────────────────────────────────────

  await runTest('BUG-014: Subtask title shows typed text', async (page, s) => {
    await page.click(s('.todo-item'));
    await waitForDetailPane(page, s);

    const addInput = await page.$(s('.add-step-input'));
    await addInput.fill('Custom step name');
    await addInput.press('Enter');
    await waitForSelectorCount(page, s('.subtask-title-input'));

    // Verify the subtask input has the correct value
    const val = await page.$eval(s('.subtask-title-input'), el => el.value);
    assert(val === 'Custom step name', 'Subtask input should show typed title, got: ' + val);
  });

  await runTest('BUG-014: Subtask title is editable', async (page, s) => {
    await page.click(s('.todo-item'));
    await waitForDetailPane(page, s);

    const addInput = await page.$(s('.add-step-input'));
    await addInput.fill('Original step');
    await addInput.press('Enter');
    await waitForSelectorCount(page, s('.subtask-title-input'));

    // Edit the subtask title
    const subtaskInput = await page.$(s('.subtask-title-input'));
    await subtaskInput.fill('Renamed step');
    await subtaskInput.press('Tab');
    await page.waitForFunction(({ selector, expectedValue }) => {
      const input = document.querySelector(selector);
      return input && input.value === expectedValue;
    }, { selector: s('.subtask-title-input'), expectedValue: 'Renamed step' }, { timeout: 10000 });

    const val = await page.$eval(s('.subtask-title-input'), el => el.value);
    assert(val === 'Renamed step', 'Subtask title should be updated, got: ' + val);
  });

  await runTest('BUG-014: Subtasks survive page refresh', async (page, s) => {
    await page.click(s('.todo-item'));
    await waitForDetailPane(page, s);

    const selectedTodoTitle = await page.$eval(s('.detail-title-input'), el => el.value);

    const addInput = await page.$(s('.add-step-input'));
    await addInput.fill('Original persisted step');
    await addInput.press('Enter');
    await waitForSelectorCount(page, s('.subtask-title-input'));

    const subtaskInput = await page.$(s('.subtask-title-input'));
    await subtaskInput.fill('Persisted renamed step');
    await subtaskInput.press('Tab');
    await waitForPersistedSubtask(page, selectedTodoTitle, 'Persisted renamed step');

    await page.goto(BASE_URL + '/TodoApp.htm', { waitUntil: 'domcontentloaded' });
    await page.waitForSelector('[class*="folder-item"]', { timeout: 10000 });
    await waitForSelectorCount(page, '[class*="todo-item"]');

    const todoTitles = await page.$$eval('[class*="todo-title"]', els => els.map(e => e.textContent));
    const todoIndex = todoTitles.indexOf(selectedTodoTitle);
    assert(todoIndex >= 0, 'Expected todo to still be present after reload: ' + selectedTodoTitle);

    const todos = await page.$$('[class*="todo-item"]');
    await todos[todoIndex].click();
    await waitForSelectorCount(page, '[class*="subtask-title-input"]');

    const persistedValues = await page.$$eval('[class*="subtask-title-input"]', els => els.map(el => el.value));
    assert(
      persistedValues.includes('Persisted renamed step'),
      'Subtask title should survive refresh, got: ' + persistedValues.join(', '));
  });

  await runTest('BUG-014: Created subtask survives page refresh without edit', async (page, s) => {
    await page.click(s('.todo-item'));
    await waitForDetailPane(page, s);

    const selectedTodoTitle = await page.$eval(s('.detail-title-input'), el => el.value);
    const createdSubtaskTitle = 'Persisted created-only step';

    const addInput = await page.$(s('.add-step-input'));
    await addInput.fill(createdSubtaskTitle);
    await addInput.press('Enter');
    await waitForSelectorCount(page, s('.subtask-title-input'));
    await waitForPersistedSubtask(page, selectedTodoTitle, createdSubtaskTitle);

    await page.goto(BASE_URL + '/TodoApp.htm', { waitUntil: 'domcontentloaded' });
    await page.waitForSelector('[class*="folder-item"]', { timeout: 10000 });
    await waitForSelectorCount(page, '[class*="todo-item"]');

    const todoTitles = await page.$$eval('[class*="todo-title"]', els => els.map(e => e.textContent));
    const todoIndex = todoTitles.indexOf(selectedTodoTitle);
    assert(todoIndex >= 0, 'Expected todo to still be present after reload: ' + selectedTodoTitle);

    const todos = await page.$$('[class*="todo-item"]');
    await todos[todoIndex].click();
    await waitForSelectorCount(page, '[class*="subtask-title-input"]');

    const persistedValues = await page.$$eval('[class*="subtask-title-input"]', els => els.map(el => el.value));
    assert(
      persistedValues.includes(createdSubtaskTitle),
      'Created subtask should survive refresh, got: ' + persistedValues.join(', '));
  });

  // ─── BUG-015: FOLDER COUNTS ON LOAD ────────────────────────────────────────

  await runTest('BUG-015: All folder counts correct on initial load', async (page, s) => {
    const counts = await page.$$eval(s('.folder-count'), els => els.map(e => e.textContent));
    const names = await page.$$eval(s('.folder-name'), els => els.map(e => e.textContent));

    // My Day: 1 (Buy groceries has IsMyDay=true)
    const myDayIdx = names.indexOf('My Day');
    assert(counts[myDayIdx] === '1', 'My Day should show 1, got: ' + counts[myDayIdx]);

    // Important: 1 (Buy groceries has IsImportant=true)
    const impIdx = names.indexOf('Important');
    assert(counts[impIdx] === '1', 'Important should show 1, got: ' + counts[impIdx]);

    // Tasks: 3 (all sample todos)
    const tasksIdx = names.indexOf('Tasks');
    assert(counts[tasksIdx] === '3', 'Tasks should show 3, got: ' + counts[tasksIdx]);
  });

  // ─── BUG-017: CLASS BINDING IN FOREACH ─────────────────────────────────────

  await runTest('BUG-017: Class binding works on todo item elements', async (page, s) => {
    // Verify todo items have correct CSS class (with suffix from CssClass minification)
    const classes = await page.$$eval(s('.todo-item'), els => els.map(e => e.className));
    assert(classes.length >= 2, 'Should have at least 2 todos');
    assert(classes[0].startsWith('todo-item'), 'Pending todo should have class starting with "todo-item", got: ' + classes[0]);

    // The third todo (Schedule dentist) is pre-completed
    const completedTodo = classes.find(c => c.includes('completed'));
    assert(completedTodo, 'Should have a completed todo with "completed" class');
  });

  await runTest('BUG-017: Title text renders correctly with class binding', async (page, s) => {
    // This specifically tests that class binding doesn't break text binding (the BUG-017 symptom)
    const titles = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(titles.includes('Buy groceries'), 'Title binding should work alongside class binding');
    assert(titles.includes('Read a book'), 'All titles should render, got: ' + titles.join(', '));
  });

  // ─── COMPLETION TESTS ──────────────────────────────────────────────────────

  await runTest('Toggle todo completion adds completed class', async (page, s) => {
    const firstTodo = await page.$(s('.todo-item:not(.completed)'));
    assert(firstTodo, 'Should have an uncompleted todo');

    const title = await firstTodo.$eval(s('.todo-title'), el => el.textContent);

    // Click the checkbox. SaveTodo rebuilds the list, so the clicked row is
    // replaced; find the row by title in the completed section instead of
    // holding on to the pre-click handle.
    const checkbox = await firstTodo.$(s('.btn-check'));
    assert(checkbox, 'Todo should have a checkbox');
    await checkbox.click();
    await page.waitForFunction(({ sel, title }) => {
      return Array.from(document.querySelectorAll(sel.item)).some(el =>
        el.querySelector(sel.title) && el.querySelector(sel.title).textContent === title
        && el.className.includes(sel.completed));
    }, { sel: { item: s('.completed-list .todo-item'), title: s('.todo-title'), completed: s('.completed').slice(1) }, title }, { timeout: 10000 });

    const classes = await page.$$eval(s('.completed-list .todo-item'), els => els.map(el => el.className));
    assert(classes.some(c => c.includes(s('.completed').slice(1))), 'Todo should have completed class after checkbox click, got: ' + classes.join(' | '));
  });

  await runTest('Completed todo moves to completed section', async (page, s) => {
    const pendingBefore = (await page.$$(s('.todo-list .todo-item'))).length;

    // Complete the first todo
    const checkbox = await page.$(s('.todo-item .btn-check'));
    await checkbox.click();
    await page.waitForFunction(({ selector, expected }) => {
      return document.querySelectorAll(selector).length === expected;
    }, { selector: s('.todo-list .todo-item'), expected: pendingBefore - 1 }, { timeout: 10000 });

    const pendingAfter = (await page.$$(s('.todo-list .todo-item'))).length;
    assert(pendingAfter === pendingBefore - 1, 'Pending count should decrease by 1, was ' + pendingBefore + ' now ' + pendingAfter);

    // Completed section should have the item
    const completedLabel = await page.$eval(s('.completed-label'), el => el.textContent);
    assert(completedLabel.includes('2'), 'Completed count should be 2 (1 pre-completed + 1 new), got: ' + completedLabel);
  });

  await runTest('Toggle subtask completion', async (page, s) => {
    await page.click(s('.todo-item'));
    await waitForDetailPane(page, s);

    // Add a subtask
    const addInput = await page.$(s('.add-step-input'));
    await addInput.fill('Test step');
    await addInput.press('Enter');
    await waitForSelectorCount(page, s('.subtask-item'));

    // Click the subtask checkbox
    const subCheck = await page.$(s('.subtask-item .btn-check'));
    assert(subCheck, 'Subtask should have a checkbox');
    await subCheck.click();
    await waitForClassState(page, s('.subtask-item'), 'completed', true);

    const subClass = await page.$eval(s('.subtask-item'), el => el.className);
    assert(subClass.includes('completed'), 'Subtask should have completed class, got: ' + subClass);
  });

  // ─── COMPLETED SECTION ─────────────────────────────────────────────────────

  await runTest('Completed section exists and is collapsed by default', async (page, s) => {
    const section = await page.$(s('.completed-section'));
    assert(section, 'Completed section should exist');

    const cls = await section.evaluate(el => el.className);
    assert(cls.includes('collapsed'), 'Completed section should be collapsed by default, got: ' + cls);
  });

  await runTest('Completed section expands on click', async (page, s) => {
    const header = await page.$(s('.completed-header'));
    assert(header, 'Completed header should exist');
    await header.click();
    await waitForClassState(page, s('.completed-section'), 'collapsed', false);

    const cls = await page.$eval(s('.completed-section'), el => el.className);
    assert(!cls.includes('collapsed'), 'Completed section should expand after click, got: ' + cls);
  });

  await runTest('Completed folder shows all completed todos in main list', async (page, s) => {
    const folders = await page.$$(s('.folder-item'));
    const names = await page.$$eval(s('.folder-name'), els => els.map(e => e.textContent));
    const completedIdx = names.indexOf('Completed');
    assert(completedIdx >= 0, 'Should have Completed folder');

    await folders[completedIdx].click();
    await waitForFolderHeader(page, s, 'Completed');
    await waitForSelectorCount(page, s('.todo-item'));

    // Completed folder should show items directly in the main todo list (not in completed section)
    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 1, 'Completed folder should show at least 1 todo in main list, got ' + todos.length);

    // Completed section should be hidden
    const sectionClass = await page.$eval(s('.completed-section'), el => el.className);
    assert(sectionClass.includes('hidden'), 'Completed section should be hidden, got: ' + sectionClass);
  });

  // ─── BUG-016: FOLDER ASSIGNMENT ────────────────────────────────────────────

  await runTest('BUG-016: Detail pane shows current folder name', async (page, s) => {
    await page.click(s('.todo-item'));
    await waitForDetailPane(page, s);

    // The folder tags show individual chips for each membership
    const chipNames = await page.$$eval(s('.folder-chip-name'), els => els.map(el => el.textContent.trim()));
    assert(chipNames.length >= 1, 'Should have at least one folder chip, got: ' + chipNames.length);
    assert(chipNames.includes('Tasks'), 'Should include Tasks chip, got: ' + JSON.stringify(chipNames));
  });

  await runTest('BUG-016: Folder picker lists all folders', async (page, s) => {
    await page.click(s('.todo-item'));
    await waitForDetailPane(page, s);

    const pickerNames = await page.$$eval(s('.folder-pick-name'), els => els.map(e => e.textContent));
    assert(pickerNames.includes('Tasks'), 'Picker should include Tasks');
    assert(pickerNames.includes('My Day'), 'Picker should include My Day');
  });

  // ─── BUG-011: VALUE BINDING ────────────────────────────────────────────────

  await runTest('BUG-011: Detail title input updates when switching todos', async (page, s) => {
    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 2, 'Need at least 2 todos');

    // Select first todo
    await todos[0].click();
    await waitForDetailPane(page, s);
    const title1 = await page.$eval(s('.detail-title-input'), el => el.value);

    // Select second todo
    await todos[1].click();
    await waitForDetailPane(page, s);
    // Wait for the title input value to actually change from the first todo's title
    await page.waitForFunction(
      ({ selector, oldTitle }) => {
        const el = document.querySelector(selector);
        return el && el.value !== oldTitle;
      },
      { selector: s('.detail-title-input'), oldTitle: title1 },
      { timeout: 10000 }
    );
    const title2 = await page.$eval(s('.detail-title-input'), el => el.value);

    assert(title1 !== title2, 'Switching todos should change detail title, first: ' + title1 + ', second: ' + title2);
  });

  // ─── FOLDER NAVIGATION ──────────────────────────────────────────────────────

  await runTest('Switch to My Day folder', async (page, s) => {
    const folders = await page.$$(s('.folder-item'));
    assert(folders.length >= 1, 'Should have folders');
    await folders[0].click();
    await waitForFolderHeader(page, s, 'My Day');
    await waitForSelectorCount(page, s('.todo-item'));

    // My Day should show "Buy groceries" (IsMyDay = true in sample data)
    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 1, 'My Day should show at least 1 todo');
  });

  await runTest('Switch to Important folder', async (page, s) => {
    const folders = await page.$$(s('.folder-item'));
    assert(folders.length >= 2, 'Should have at least 2 folders');
    await folders[1].click();
    await waitForFolderHeader(page, s, 'Important');
    await waitForSelectorCount(page, s('.todo-item'));

    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 1, 'Important should show at least 1 todo');
  });

  // ─── PANE COLLAPSE ──────────────────────────────────────────────────────────

  await runTest('Collapse and expand left pane', async (page, s) => {
    const toggleBtn = await page.$(s('.btn-toggle-left'));
    assert(toggleBtn, 'Toggle button should exist');
    await toggleBtn.click();
    await waitForClassState(page, s('.pane-left'), 'collapsed', true);

    const collapsed = await page.$(s('.pane-left.collapsed'));
    assert(collapsed, 'Left pane should have collapsed class');

    await toggleBtn.click();
    await waitForClassState(page, s('.pane-left'), 'collapsed', false);

    const expanded = await page.$(s('.pane-left:not(.collapsed)'));
    assert(expanded, 'Left pane should expand again');
  });

  // ─── BUG-019: DRAG AND DROP ──────────────────────────────────────────────────

  // Helper: simulate HTML5 drag-and-drop with DataTransfer between two elements
  // sourceSelector/targetSelector are CSS selectors; srcIdx/tgtIdx pick which match (default 0)
  async function simulateDragDrop(page, sourceSelector, targetSelector, srcIdx = 0, tgtIdx = 0) {
    await page.evaluate(({ src, tgt, si, ti }) => {
      const source = document.querySelectorAll(src)[si];
      const target = document.querySelectorAll(tgt)[ti];
      if (!source || !target) return;

      const dt = new DataTransfer();
      source.dispatchEvent(new DragEvent('dragstart', { dataTransfer: dt, bubbles: true }));
      target.dispatchEvent(new DragEvent('dragenter', { dataTransfer: dt, bubbles: true }));
      target.dispatchEvent(new DragEvent('dragover', { dataTransfer: dt, bubbles: true }));
      target.dispatchEvent(new DragEvent('drop', { dataTransfer: dt, bubbles: true }));
      source.dispatchEvent(new DragEvent('dragend', { dataTransfer: dt, bubbles: true }));
    }, { src: sourceSelector, tgt: targetSelector, si: srcIdx, ti: tgtIdx });
  }

  await runTest('BUG-019: Drag todo to My Day folder sets IsMyDay', async (page, s) => {
    // "Read a book" (second todo) has IsMyDay=false — drag it to My Day
    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 2, 'Need at least 2 todos');

    // Simulate drag-and-drop: 2nd todo (index 1) to My Day folder (index 0)
    await simulateDragDrop(page, s('.todo-item'), s('.folder-item'), 1, 0);

    // Switch to My Day folder to verify the todo now appears
    const folders = await page.$$(s('.folder-item'));
    await folders[0].click();
    await waitForFolderHeader(page, s, 'My Day');
    await waitForTodoTitle(page, s, 'Read a book');
    const myDayTodos = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(myDayTodos.includes('Read a book'), 'Read a book should appear in My Day after drag, got: ' + myDayTodos.join(', '));
  });

  await runTest('BUG-019: Drag todo to Important folder sets IsImportant', async (page, s) => {
    // "Read a book" (second todo) has IsImportant=false — drag it to Important
    const todos = await page.$$(s('.todo-item'));
    assert(todos.length >= 2, 'Need at least 2 todos');

    // Drag second todo (index 1) to Important folder (index 1)
    await simulateDragDrop(page, s('.todo-item'), s('.folder-item'), 1, 1);

    // Switch to Important folder to verify
    const folders = await page.$$(s('.folder-item'));
    await folders[1].click();
    await waitForFolderHeader(page, s, 'Important');
    await waitForTodoTitle(page, s, 'Read a book');
    const impTodos = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(impTodos.includes('Read a book'), 'Read a book should appear in Important after drag, got: ' + impTodos.join(', '));
  });

  // ─── BUG-005: @IF GATE IN ITEM TEMPLATES ───────────────────────────────────

  await runTest('BUG-005: @if gate toggles star between important/not', async (page, s) => {
    // "Buy groceries" is important (filled star ★), "Read a book" is not (empty star ☆)
    const todoItems = await page.$$(s('.todo-item'));
    assert(todoItems.length >= 2, 'Need at least 2 todos');

    // First todo should have filled star (class="star important")
    const star1 = await todoItems[0].$(s('.star'));
    const starClass1 = await star1.evaluate(el => el.className);
    assert(starClass1.includes('important'), 'First todo should have important star');

    // Second todo should have empty star (class="star" without important)
    const star2 = await todoItems[1].$(s('.star'));
    const starClass2 = await star2.evaluate(el => el.className);
    assert(!starClass2.includes('important'), 'Second todo should have non-important star');

    // Click the empty star to toggle importance. SaveTodo rebuilds the list,
    // so wait on the re-rendered second row rather than the clicked handle.
    await star2.click();
    await waitForStarClass(page, s, 1, true);

    // After click, the star should now be important (gate should flip)
    const updatedTodo = (await page.$$(s('.todo-item')))[1];
    const updatedStar = await updatedTodo.$(s('.star'));
    const updatedClass = await updatedStar.evaluate(el => el.className);
    assert(updatedClass.includes('important'), 'Star should become important after click, got: ' + updatedClass);
  });

  await runTest('BUG-005b: Toggling star back removes important class (un-star)', async (page, s) => {
    // "Buy groceries" starts important — click its star to un-star it
    const todoItems = await page.$$(s('.todo-item'));
    assert(todoItems.length >= 1, 'Need at least 1 todo');

    const star = await todoItems[0].$(s('.star'));
    const classBefore = await star.evaluate(el => el.className);
    assert(classBefore.includes('important'), 'First todo should start important, got: ' + classBefore);

    // Click to un-star (the row is re-rendered, so wait on the new first row)
    await star.click();
    await waitForStarClass(page, s, 0, false);

    // Re-query after DOM update
    const updatedTodo = (await page.$$(s('.todo-item')))[0];
    const updatedStar = await updatedTodo.$(s('.star'));
    const classAfter = await updatedStar.evaluate(el => el.className);
    assert(!classAfter.includes('important'), 'Star should lose important after click, got: ' + classAfter);

    // Click again to re-star — verify round-trip
    await updatedStar.click();
    await waitForStarClass(page, s, 0, true);

    const reTodo = (await page.$$(s('.todo-item')))[0];
    const reStar = await reTodo.$(s('.star'));
    const classRound = await reStar.evaluate(el => el.className);
    assert(classRound.includes('important'), 'Star should regain important after second click, got: ' + classRound);
  });

  // ─── COMPLETED FOLDER BEHAVIOR ─────────────────────────────────────────────

  await runTest('BUG-020: Completed folder shows items in main list, not completed section', async (page, s) => {
    const folders = await page.$$(s('.folder-item'));
    const names = await page.$$eval(s('.folder-name'), els => els.map(e => e.textContent));
    const completedIdx = names.indexOf('Completed');
    await folders[completedIdx].click();
    await waitForFolderHeader(page, s, 'Completed');

    // Items should be in the main todo-list, not the completed section
    const mainTodos = await page.$$(s('.todo-list .todo-item'));
    assert(mainTodos.length >= 1, 'Completed folder should show items in main list');

    // Completed section should be hidden
    const sectionVisible = await page.$eval(s('.completed-section'), el => {
      return window.getComputedStyle(el).display !== 'none';
    });
    assert(!sectionVisible, 'Completed section should be hidden when Completed folder selected');
  });

  // ─── PERSISTENCE ────────────────────────────────────────────────────────────

  await runTest('Data persists across page reload', async (page, s) => {
    // Verify sample data loads from IndexedDB on initial page load
    let titles = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(titles.length >= 1, 'Should have at least 1 todo from IndexedDB');
    const knownTitle = titles[0];

    // Reload the page — IndexedDB sample data should survive
    await page.reload({ waitUntil: 'domcontentloaded' });
    await page.waitForSelector(s('.folder-item'), { timeout: 10000 });
    await waitForSelectorCount(page, s('.todo-item'));

    // Assert sample data is still present after reload
    titles = await page.$$eval(s('.todo-title'), els => els.map(e => e.textContent));
    assert(titles.includes(knownTitle), 'Sample todo should persist after reload, got: ' + titles.join(', '));
  });

  await runTest('A todo added after a reload gets a new id and keeps the stored ones', async (page, s) => {
    // The sample todos are stored as id_1..id_3. After a reload the id counter
    // must start past them, or the new todo overwrites "Buy groceries".
    await waitForPersistedTodos(page, () => true, 'sample todos stored');
    const before = await getPersistedTodos(page);
    await page.reload({ waitUntil: 'domcontentloaded' });
    await page.waitForSelector(s('.folder-item'), { timeout: 10000 });
    await waitForSelectorCount(page, s('.todo-item'));

    const input = await page.$(s('.add-task-input'));
    await input.fill('Added after reload');
    await input.press('Enter');
    await waitForTodoTitle(page, s, 'Added after reload');

    const deadline = Date.now() + 10000;
    let after = [];
    while (Date.now() < deadline) {
      after = await getPersistedTodos(page);
      if (after.some(t => t && t.Title === 'Added after reload')) break;
      await new Promise(resolve => setTimeout(resolve, 100));
    }
    const ids = after.map(t => t.Id);
    assert(after.length === before.length + 1,
      'Stored todos should grow by one, got: ' + after.map(t => t.Id + '=' + t.Title).join(', '));
    assert(new Set(ids).size === ids.length, 'Stored ids should be unique, got: ' + ids.join(', '));
    before.forEach(b => assert(after.some(a => a.Id === b.Id && a.Title === b.Title),
      'Stored todo ' + b.Id + ' "' + b.Title + '" should survive, got: ' + after.map(t => t.Id + '=' + t.Title).join(', ')));
  });

  // ─── PARENT-METHOD EVENT BINDING (Model.OnSelect) ─────────────────────────

  await runTest('REG-001: Model.OnSelect(todo) triggers selection on parent ViewModel', async (page, s) => {
    // Verify at least one todo item exists
    const todoItems = await page.$$(s('.todo-item'));
    assert(todoItems.length >= 2, 'Need at least 2 todos, got: ' + todoItems.length);

    // Click the second todo and check it gets a selected visual cue
    await todoItems[1].click();
    await waitForDetailPane(page, s);

    // The right pane should exist after selection
    const rightPane = await page.$(s('.pane-right'));
    assert(rightPane, 'Right pane should appear after clicking a todo via Model.OnSelect');
  });

  await runTest('REG-002: Switching selected todo updates selection', async (page, s) => {
    const todoItems = await page.$$(s('.todo-item'));
    assert(todoItems.length >= 2, 'Need at least 2 todos');

    // Click first todo
    await todoItems[0].click();
    await waitForDetailPane(page, s);

    // Click second todo
    await todoItems[1].click();
    await waitForDetailPane(page, s);

    // Right pane should still be visible
    const pane = await page.$(s('.pane-right'));
    assert(pane, 'Right pane should still be visible after switching selection');
  });

  await runTest('REG-003: Star toggle and selection work independently', async (page, s) => {
    // This tests that item events (star toggle) and parent method events
    // (Model.OnSelect) both work from the same foreach item template.
    const todoItems = await page.$$(s('.todo-item'));
    assert(todoItems.length >= 1, 'Need at least 1 todo');

    // Toggle star on first todo
    const star = await todoItems[0].$(s('.star'));
    assert(star, 'Todo should have a star element');
    const classBefore = await star.evaluate(el => el.className);

    await star.click();
    // Wait for the re-rendered first row's star to flip (the list is rebuilt
    // on save, so the clicked handle goes stale)
    await waitForStarClass(page, s, 0, !classBefore.includes('important'));

    const updatedItems = await page.$$(s('.todo-item'));
    const updatedStar = await updatedItems[0].$(s('.star'));
    const classAfter = await updatedStar.evaluate(el => el.className);

    // Star class should have changed
    assert(classBefore !== classAfter,
      'Star class should change after click. Before: ' + classBefore + ', After: ' + classAfter);

    // Now click the todo itself (not the star) to trigger selection
    await updatedItems[0].click();
    await waitForDetailPane(page, s);

    // Right pane should appear (selection via Model.OnSelect)
    const pane = await page.$(s('.pane-right'));
    assert(pane, 'Right pane should appear after clicking todo item body');
  });

  // ─── CALLCONTEXT: ROOT CONTEXT ON DOM EVENTS ─────────────────────────────

  // Helper: check if CallContext test hook is available in the generated JS.
  // The hook is exposed on window.__callContext by CallContext's static constructor.
  async function hasCallContext(page) {
    return await page.evaluate(() =>
      typeof window.__callContext === 'object' &&
      window.__callContext !== null &&
      typeof window.__callContext.getCurrent === 'function');
  }

  // Canary test: hard-fail if the CallContext debug bridge is missing.
  // This prevents all subsequent CALLCTX tests from silently skipping.
  await runTest('CALLCTX-000: CallContext debug bridge is present', async (page, s) => {
    const available = await hasCallContext(page);
    assert(available, 'window.__callContext bridge must be present — ExposeDebugAccessors() did not run');
  });

  await runTest('CALLCTX-001: Click creates CallContext with valid fields', async (page, s) => {

    // Before any click, context should be null
    const ctxBefore = await page.evaluate(() => window.__callContext.getCurrent());
    assert(ctxBefore === null, 'CallContext should be null before any interaction, got: ' + JSON.stringify(ctxBefore));

    // Click a todo item — EventBinder should create a root CallContext
    const todoItem = await page.$(s('.todo-item'));
    if (!todoItem) {
      // Fallback: click any interactive element if no todos loaded
      await page.click(s('.folder-item'));
    } else {
      await todoItem.click();
    }
    await waitForCallContext(page);

    // Verify CallContext.Current was set
    const ctx = await page.evaluate(() => window.__callContext.getCurrent());

    assert(ctx !== null, 'CallContext.Current should not be null after click');
    assert(ctx.actionId >= 0, 'ActionId should be >= 0, got: ' + ctx.actionId);
    assert(typeof ctx.traceId === 'string' && ctx.traceId.length === 32,
      'TraceId should be 32 hex chars, got: ' + ctx.traceId);
    assert(/^[0-9a-f]{32}$/.test(ctx.traceId),
      'TraceId should be hex only, got: ' + ctx.traceId);
    assert(typeof ctx.spanId === 'string' && ctx.spanId.length === 16,
      'SpanId should be 16 hex chars, got: ' + ctx.spanId);
    assert(/^[0-9a-f]{16}$/.test(ctx.spanId),
      'SpanId should be hex only, got: ' + ctx.spanId);
    assert(ctx.parentSpanId === null, 'Root context parentSpanId should be null');
    assert(ctx.depth === 0, 'Root context depth should be 0, got: ' + ctx.depth);
  });

  await runTest('CALLCTX-002: Each click creates new root context', async (page, s) => {
    const folders = await page.$$(s('.folder-item'));
    assert(folders.length >= 2, 'Need at least 2 folder items');

    // Click first folder, capture traceId
    await folders[0].click();
    await waitForCallContext(page);
    const ctx1 = await page.evaluate(() => window.__callContext.getCurrent());
    assert(ctx1 !== null, 'First click should create a context');

    // Click second folder, capture new traceId
    await folders[1].click();
    await waitForNewCallContext(page, ctx1.traceId);
    const ctx2 = await page.evaluate(() => window.__callContext.getCurrent());
    assert(ctx2 !== null, 'Second click should create a context');

    assert(ctx2.actionId > ctx1.actionId,
      'Second action should have higher ActionId: ' + ctx1.actionId + ' vs ' + ctx2.actionId);
    assert(ctx2.traceId !== ctx1.traceId,
      'Each click should get a new traceId: ' + ctx1.traceId + ' vs ' + ctx2.traceId);
  });

  // ─── CALLCONTEXT: ASYNC PROPAGATION ─────────────────────────────────────────

  await runTest('CALLCTX-003: Context null when idle (no user action)', async (page, s) => {
    // On fresh page load, before any user interaction, context should be null
    const ctx = await page.evaluate(() => window.__callContext.getCurrent());
    assert(ctx === null, 'CallContext should be null on fresh load, got: ' + JSON.stringify(ctx));
  });

  await runTest('CALLCTX-004: Context survives through async task execution', async (page, s) => {
    // Click a folder to create a root context
    const folder = await page.$(s('.folder-item'));
    await folder.click();
    await waitForCallContext(page);

    const traceIdAfterClick = await page.evaluate(() => {
      var c = window.__callContext.getCurrent();
      return c ? c.traceId : null;
    });
    assert(traceIdAfterClick !== null, 'Should have traceId after click');

    // Try adding a todo if input exists (triggers async TaskScheduler work)
    const input = await page.$(s('.add-task-input'));
    if (input) {
      await input.fill('CallContext test task');
      await input.press('Enter');
      await waitForNewCallContext(page, traceIdAfterClick);
    } else {
      // Fallback: click another folder (still triggers async skin work)
      const folders = await page.$$(s('.folder-item'));
      if (folders.length >= 2) {
        await folders[1].click();
        await waitForNewCallContext(page, traceIdAfterClick);
      }
    }

    // After async work settles, context from latest action should exist
    const traceIdAfterAsync = await page.evaluate(() => {
      var c = window.__callContext.getCurrent();
      return c ? c.traceId : null;
    });
    assert(traceIdAfterAsync !== null,
      'CallContext should exist after async operations');
    assert(/^[0-9a-f]{32}$/.test(traceIdAfterAsync),
      'TraceId should be valid hex after async, got: ' + traceIdAfterAsync);
  });

  // ─── CALLCONTEXT: XHR TRACEPARENT INJECTION ─────────────────────────────────

  await runTest('CALLCTX-005: XHR carries traceparent header', async (page, s) => {
    // Click a folder to establish a root context
    await page.click(s('.folder-item'));
    await waitForCallContext(page);

    // Invoke the OnBeforeSend hook via our test bridge — it calls the real
    // hook with a mock request object that captures setRequestHeader calls
    const headers = await page.evaluate(() => window.__callContext.testXhrHook());

    assert(headers.traceparent !== undefined && headers.traceparent !== null,
      'XHR hook should inject traceparent header, got headers: ' + JSON.stringify(headers));
  });

  await runTest('CALLCTX-006: Traceparent format matches W3C spec', async (page, s) => {
    // Click to establish context
    await page.click(s('.folder-item'));
    await waitForCallContext(page);

    const ctx = await page.evaluate(() => window.__callContext.getCurrent());
    assert(ctx !== null, 'Should have context after click');

    // Get the traceparent that would be injected into an XHR
    const headers = await page.evaluate(() => window.__callContext.testXhrHook());
    const traceparent = headers.traceparent;

    assert(traceparent !== undefined, 'Should have traceparent header');

    // W3C traceparent format: 00-{32 hex traceId}-{16 hex spanId}-01
    var regex = /^00-[0-9a-f]{32}-[0-9a-f]{16}-01$/;
    assert(regex.test(traceparent),
      'Traceparent should match W3C format, got: ' + traceparent);

    // Verify the traceId and spanId match the active context
    var parts = traceparent.split('-');
    assert(parts[1] === ctx.traceId,
      'Traceparent traceId should match context: ' + parts[1] + ' vs ' + ctx.traceId);
    assert(parts[2] === ctx.spanId,
      'Traceparent spanId should match context: ' + parts[2] + ' vs ' + ctx.spanId);
  });

  // ─── CALLCONTEXT: TODOAPP INTEGRATION ───────────────────────────────────────

  await runTest('CALLCTX-007: Add todo works with CallContext active', async (page, s) => {
    // This test validates that EventBinder's CallContext hooks don't break
    // normal event dispatch. If no todos loaded (pre-existing issue), we
    // still verify the add-task input works with EventBinder hooks active.
    const input = await page.$(s('.add-task-input'));
    if (!input) {
      console.log('    (SKIP — add-task-input not found)');
      return;
    }

    const initialCount = (await page.$$(s('.todo-item'))).length;
    await input.fill('Integration test task');
    await input.press('Enter');
    await waitForSelectorCount(page, s('.todo-item'), initialCount + 1);

    const newCount = (await page.$$(s('.todo-item'))).length;
    assert(newCount >= initialCount,
      'Todo count should not decrease after add, was ' + initialCount + ' now ' + newCount);
  });

  await runTest('CALLCTX-008: Folder switch works with CallContext active', async (page, s) => {
    // Validates that switching folders (click events + async skin updates)
    // works correctly with CallContext hooks in EventBinder.
    const folders = await page.$$(s('.folder-item'));
    assert(folders.length >= 4, 'Should have at least 4 system folders');

    // Switch to My Day
    const folderNames = await page.$$eval(s('.folder-name'), els => els.map(e => e.textContent));
    const myDayIdx = folderNames.indexOf('My Day');
    assert(myDayIdx >= 0, 'Should find My Day folder');
    await folders[myDayIdx].click();
    await waitForFolderHeader(page, s, 'My Day');

    const header = await page.$eval(s('.current-folder-name'), el => el.textContent);
    assert(header === 'My Day', 'Header should show My Day after switch, got: ' + header);

    // Switch to Tasks
    const tasksIdx = folderNames.indexOf('Tasks');
    await folders[tasksIdx].click();
    await waitForFolderHeader(page, s, 'Tasks');

    const header2 = await page.$eval(s('.current-folder-name'), el => el.textContent);
    assert(header2 === 'Tasks', 'Header should show Tasks after switch, got: ' + header2);
  });

  await runTest('CALLCTX-009: Context restored after each task execution', async (page, s) => {
    // Verify that clicking two different elements yields two distinct contexts,
    // proving that ExecuteTask properly saves/restores CallContext.Current.
    const folders = await page.$$(s('.folder-item'));
    assert(folders.length >= 2, 'Need at least 2 folder items');

    // First click — capture context
    await folders[0].click();
    await waitForCallContext(page);
    const ctx1 = await page.evaluate(() => window.__callContext.getCurrent());
    assert(ctx1 !== null, 'First click should create a context');

    // Second click — should get entirely new root context (not the first one)
    await folders[1].click();
    await waitForNewCallContext(page, ctx1.traceId);
    const ctx2 = await page.evaluate(() => window.__callContext.getCurrent());
    assert(ctx2 !== null, 'Second click should create a context');

    // Contexts must differ — proves save/restore works, not leaking
    assert(ctx2.traceId !== ctx1.traceId,
      'Each click must create independent context (save/restore works): ' +
      ctx1.traceId + ' vs ' + ctx2.traceId);
    assert(ctx2.actionId > ctx1.actionId,
      'ActionId must increment: ' + ctx1.actionId + ' vs ' + ctx2.actionId);
  });

  await runTest('CALLCTX-010: XHR hook is no-op when context is null', async (page, s) => {
    // On fresh page load (no clicks), testXhrHook should return empty headers
    const headers = await page.evaluate(() => window.__callContext.testXhrHook());
    assert(headers.traceparent === undefined,
      'traceparent should not be set when no context is active, got: ' + JSON.stringify(headers));
  });

  // ─── BATCHED BINDING FLUSH (GraphFlushCoordinator.BatchingEnabled) ───────

  await runTest('BATCH-001: Progress text reflects the current folder', async (page, s) => {
    const pending = (await page.$$(s('.todo-list .todo-item'))).length;
    const completedLabel = await page.$eval(s('.completed-label'), el => el.textContent);
    const done = parseInt(completedLabel.replace(/\D/g, ''), 10);
    const text = await page.$eval(s('.progress-text'), el => el.textContent);
    assert(text === done + ' of ' + (pending + done) + ' done',
      'Progress text should be "' + done + ' of ' + (pending + done) + ' done", got: ' + text);
  });

  await runTest('BATCH-002: Complete all moves every pending todo in one action', async (page, s) => {
    const pending = (await page.$$(s('.todo-list .todo-item'))).length;
    const completedLabel = await page.$eval(s('.completed-label'), el => el.textContent);
    const doneBefore = parseInt(completedLabel.replace(/\D/g, ''), 10);
    assert(pending > 0, 'Need pending todos');

    await page.click(s('.btn-complete-all'));
    await page.waitForFunction(({ selector }) => document.querySelectorAll(selector).length === 0,
      { selector: s('.todo-list .todo-item') }, { timeout: 10000 });

    const total = pending + doneBefore;
    const labelAfter = await page.$eval(s('.completed-label'), el => el.textContent);
    assert(labelAfter.includes(String(total)), 'Completed count should be ' + total + ', got: ' + labelAfter);
    const text = await page.$eval(s('.progress-text'), el => el.textContent);
    assert(text === total + ' of ' + total + ' done', 'Progress text should show all done, got: ' + text);

    // Every row in the completed section carries the completed class.
    await page.click(s('.completed-header'));
    await waitForSelectorCount(page, s('.completed-list .todo-item'), total);
    const classes = await page.$$eval(s('.completed-list .todo-item'), els => els.map(e => e.className));
    const map = await buildClassMap(page);
    const completedClass = map['completed'] || 'completed';
    assert(classes.every(c => c.includes(completedClass)), 'All rows should be completed, got: ' + classes.join(' | '));

    // Completed folder count in the sidebar matches.
    const folderCounts = await page.$$eval(s('.folder-item'), els => els.map(e => e.textContent));
    assert(folderCounts.some(t => t.includes('Completed') && t.includes(String(total))),
      'Completed folder should show ' + total + ', got: ' + folderCounts.join(' | '));
  });

  await runTest('BATCH-003: Reopen all restores the pending list and persists', async (page, s) => {
    const pending = (await page.$$(s('.todo-list .todo-item'))).length;
    const completedLabel = await page.$eval(s('.completed-label'), el => el.textContent);
    const doneBefore = parseInt(completedLabel.replace(/\D/g, ''), 10);
    const total = pending + doneBefore;

    await page.click(s('.btn-complete-all'));
    await page.waitForFunction(({ selector }) => document.querySelectorAll(selector).length === 0,
      { selector: s('.todo-list .todo-item') }, { timeout: 10000 });

    await page.click(s('.btn-reopen-all'));
    await waitForSelectorCount(page, s('.todo-list .todo-item'), total);

    const text = await page.$eval(s('.progress-text'), el => el.textContent);
    assert(text === '0 of ' + total + ' done', 'Progress text should show nothing done, got: ' + text);
    const labelAfter = await page.$eval(s('.completed-label'), el => el.textContent);
    assert(labelAfter.includes('(0)'), 'Completed count should be 0, got: ' + labelAfter);

    // Persisted state agrees after reload. Wait for the writes to land first;
    // a reload issued while the UpSerts are in flight aborts them.
    await waitForPersistedTodos(page, t => !t.IsCompleted, 'all todos reopened');
    await page.reload({ waitUntil: 'domcontentloaded' });
    await page.waitForSelector(s('.folder-item'), { timeout: 10000 });
    await waitForSelectorCount(page, s('.todo-list .todo-item'), total);
  });

  await runTest('BATCH-004: Starring one todo updates the sidebar count in the next flush', async (page, s) => {
    const countOf = async (name) => {
      const texts = await page.$$eval(s('.folder-item'), els => els.map(e => e.textContent.replace(/\s+/g, ' ').trim()));
      const row = texts.find(t => t.includes(name));
      return parseInt(row.replace(/\D/g, ''), 10);
    };
    const importantBefore = await countOf('Important');

    // Second sample todo ("Read a book") starts un-starred.
    const star = (await page.$$(s('.todo-item .star')))[1];
    assert(star, 'Second todo should have a star');
    await star.click();
    await waitForStarClass(page, s, 1, true);

    await page.waitForFunction(({ selector, name, expected }) => {
      const row = Array.from(document.querySelectorAll(selector)).map(e => e.textContent).find(t => t.includes(name));
      return !!row && parseInt(row.replace(/\D/g, ''), 10) === expected;
    }, { selector: s('.folder-item'), name: 'Important', expected: importantBefore + 1 }, { timeout: 10000 });
    assert(await countOf('Important') === importantBefore + 1, 'Important count should grow by one after a single star click');
  });

  // ─── RESULTS ────────────────────────────────────────────────────────────────

  console.log('\n=== E2E Results: ' + results.passed + ' passed, ' + results.failed + ' failed ===\n');

  results.tests.filter(t => t.status === 'FAIL').forEach(t => {
    console.log('FAIL: ' + t.name);
    console.log('  ' + t.error);
    console.log('');
  });

  await browser.close();
  if (_server) _server.close();
  process.exit(results.failed > 0 ? 1 : 0);
})();
