namespace NScript.Converter.Test.TypeConverterTests
{
    using System.IO;
    using System.Linq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Mono.Cecil;

    /// <summary>
    /// A [JsonType] keeps fields in a hidden side object that nothing creates for it, so a
    /// public field gave bad JS (#201). The compiler now stops with an error instead.
    /// </summary>
    [TestClass]
    public class JsonTypeFieldTests
    {
        [TestMethod]
        public void JsonTypeWithPublicField_IsABuildError()
        {
            ConverterContext context = ConverterTestHelpers.McsContext;
            TypeDefinition dto = JsonTypeFieldTests.CreateJsonType(context, FieldAttributes.Public);

            var error = Assert.ThrowsException<InvalidDataException>(() => context.GetTypeKind(dto));
            StringAssert.Contains(error.Message, "Fixtures201.Dto");
            StringAssert.Contains(error.Message, "extern");
        }

        [TestMethod]
        public void JsonTypeWithPrivateField_IsStillAJsonType()
        {
            ConverterContext context = ConverterTestHelpers.McsContext;
            TypeDefinition dto = JsonTypeFieldTests.CreateJsonType(context, FieldAttributes.Private);

            Assert.AreEqual(ConverterContext.TypeKind.JSONType, context.GetTypeKind(dto));
        }

        private static TypeDefinition CreateJsonType(ConverterContext context, FieldAttributes fieldAccess)
        {
            ModuleDefinition module = ModuleDefinition.CreateModule("JsonTypeFieldFixture", ModuleKind.Dll);
            TypeDefinition dto = new TypeDefinition(
                "Fixtures201",
                "Dto",
                TypeAttributes.Public | TypeAttributes.Class,
                context.ClrKnownReferences.Object);
            module.Types.Add(dto);

            MethodDefinition attributeConstructor = context.KnownReferences.JsonTypeAttribute
                .Resolve()
                .Methods
                .First(method => method.IsConstructor && !method.IsStatic && !method.HasParameters);
            dto.CustomAttributes.Add(new CustomAttribute(attributeConstructor));
            dto.Fields.Add(new FieldDefinition("Name", fieldAccess, context.ClrKnownReferences.String));
            return dto;
        }
    }
}
