//-----------------------------------------------------------------------
// <copyright file="ExpressionStatement.cs" company="">
//     Copyright (c) . All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace NScript.JST
{
    using System;
    using System.Collections.Generic;
    using NScript.Utils;

    /// <summary>
    /// Definition for ExpressionStatement
    /// </summary>
    public class ExpressionStatement : Statement
    {
        /// <summary>
        /// Backing store for expression.
        /// </summary>
        private readonly Expression expression;

        public ExpressionStatement(
            Location location,
            IdentifierScope scope,
            Expression expression,
            bool isDirective = false)
            : this(location, scope, expression, isDirective, false)
        {
        }

        public ExpressionStatement(
            Location location,
            IdentifierScope scope,
            Expression expression,
            bool isDirective,
            bool isInDirectivePrologue)
            : base(location, scope)
        {
            this.expression = expression;
            this.IsDirective = isDirective;
            this.IsInDirectivePrologue = isInDirectivePrologue;
        }

        /// <summary>
        /// Whether the source wrote the exact, unescaped 'use strict' string in a directive
        /// prologue. Other strings must not activate strict mode (#262).
        /// </summary>
        public bool IsDirective { get; }

        /// <summary>
        /// Whether this statement belongs to the body's leading string-literal directive
        /// prologue. The whole prologue must be written before hoisted declarations.
        /// </summary>
        public bool IsInDirectivePrologue { get; }

        /// <summary>
        /// Gets the expression.
        /// </summary>
        /// <value>The expression.</value>
        public Expression Expression
        {
            get
            {
                return this.expression;
            }
        }

        /// <summary>
        /// Creates the assignment expression.
        /// </summary>
        /// <param name="leftExpression">The left expression.</param>
        /// <param name="rightExpression">The right expression.</param>
        /// <returns>Expression statment with assignment.</returns>
        public static ExpressionStatement CreateAssignmentExpression(
            Expression leftExpression,
            Expression rightExpression)
        {
            if (leftExpression is IdentifierExpression
                || leftExpression is IndexExpression)
            {
                return new ExpressionStatement(
                    leftExpression.Location,
                    leftExpression.Scope,
                    new BinaryExpression(
                        leftExpression.Location,
                        leftExpression.Scope,
                        BinaryOperator.Assignment,
                        leftExpression,
                        rightExpression));
            }
            else
            {
                throw new ArgumentException("leftExpression");
            }
        }

        /// <summary>
        /// Creates the method call expression.
        /// </summary>
        /// <param name="leftExpression">The left expression.</param>
        /// <param name="arguments">The arguments.</param>
        /// <returns></returns>
        public static ExpressionStatement CreateMethodCallExpression(
            Expression leftExpression,
            params Expression[] arguments)
        {
            return ExpressionStatement.CreateMethodCallExpression(
                leftExpression,
                (IList<Expression>) arguments);
        }

        /// <summary>
        /// Creates the method call expression.
        /// </summary>
        /// <param name="leftExpression">The left expression.</param>
        /// <param name="arguments">The arguments.</param>
        /// <returns></returns>
        public static ExpressionStatement CreateMethodCallExpression(
            Expression leftExpression,
            IList<Expression> arguments)
        {
            return new ExpressionStatement(
                leftExpression.Location,
                leftExpression.Scope,
                new MethodCallExpression(
                    leftExpression.Location,
                    leftExpression.Scope,
                    leftExpression,
                    arguments));
        }

        /// <summary>
        /// Serializes the specified serializer.
        /// </summary>
        /// <param name="serializer">The serializer.</param>
        public override void Serialize(NScript.Utils.ICustomSerializer serializer)
        {
            serializer.AddValue("expression", this.Expression);
        }

        /// <summary>
        /// Writes to the specified writer.
        /// </summary>
        /// <param name="writer">The writer.</param>
        public override void Write(JSWriter writer)
        {
            if (this.Expression == null)
            {
                return;
            }
            if (this.Expression is FunctionExpression funcExpression)
            {
                writer.WriteNewLine()
                    .Write(funcExpression);
            }
            else
            {
                writer.WriteNewLine()
                    .EnterLocation(this.Location);

                // A statement that starts with '{' is a block: keep an object literal an expression.
                // Keep every source string in the directive prologue bare. A non-strict string
                // whose value is 'use strict' is re-escaped so it cannot activate strict mode.
                if (this.Expression is StringLiteralExpression stringLiteral
                    && this.IsInDirectivePrologue)
                {
                    stringLiteral.Write(writer, isNonStrictDirective: !this.IsDirective);
                }
                else if (ExpressionStatement.StartsWithObjectLiteralOrFunction(this.Expression)
                    || (this.Expression is StringLiteralExpression
                        && !this.IsDirective
                        && !this.IsInDirectivePrologue))
                {
                    writer.Write(this.Expression, true);
                }
                else
                {
                    writer.Write(this.Expression);
                }

                writer.Write(Symbols.SemiColon)
                    .LeaveLocation();
            }
        }

        /// <summary>
        /// Whether the expression's leftmost operand is an object or function literal. Both
        /// require expression context at statement start; otherwise '{' starts a block and
        /// 'function' starts a declaration. Parentheses the writer adds on the way down are
        /// ignored: a statement wrapped once more is still valid.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>true if the statement needs parentheses for its first token.</returns>
        private static bool StartsWithObjectLiteralOrFunction(Expression expression)
        {
            while (expression != null
                && !(expression is InlineObjectInitializer)
                && !(expression is FunctionExpression))
            {
                expression = ExpressionStatement.LeftmostChild(expression);
            }

            return expression != null;
        }

        /// <summary>
        /// The child whose output starts the expression's output, as each Write method emits it.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>The child, or null when the expression writes its own token first.</returns>
        private static Expression LeftmostChild(Expression expression)
        {
            switch (expression)
            {
                case MethodCallExpression call:
                    return call.MethodExpression;
                case IndexExpression index:
                    return index.LeftExpression is IdentifierExpression left && left.Identifier.IsEmpty
                        ? index.RightExpression
                        : index.LeftExpression;
                case BinaryExpression binary:
                    return binary.Left;
                case ConditionalOperatorExpression conditional:
                    return conditional.Condition;
                case ExpressionsList list:
                    return list.Expressions[0];
                case UnaryExpression unary
                    when unary.Operator == UnaryOperator.PostIncrement
                        || unary.Operator == UnaryOperator.PostDecrement:
                    return unary.NestedExpression;
                default:
                    return null;
            }
        }
    }
}
