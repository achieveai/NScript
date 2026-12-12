namespace NScript.Converter.Test.TypeConverterTests
{
    using System.IO;
    using System.Linq;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Mono.Cecil;

    /// <summary>
    /// A [JsonType] keeps fields in a hidden side object that plain JSON construction does not
    /// create, so a non-private field gave bad JS (#201). The compiler now stops with an error instead.
    /// </summary>
    [TestClass]
    public class JsonTypeFieldTests
    {
        [DataTestMethod]
        [DataRow(FieldAttributes.Public)]
        [DataRow(FieldAttributes.Assembly)]
        [DataRow(FieldAttributes.Family)]
        public void JsonTypeWithNonPrivateField_IsABuildError(FieldAttributes fieldAccess)
        {
            ConverterContext context = ConverterTestHelpers.McsContext;
            TypeDefinition dto = JsonTypeFieldTests.CreateJsonType(context, fieldAccess);

            var error = Assert.ThrowsException<InvalidDataException>(() => context.GetTypeKind(dto));
            StringAssert.Contains(error.Message, "Fixtures201.Dto");
            StringAssert.Contains(error.Message, "non-private instance fields");
            StringAssert.Contains(error.Message, "use extern properties");
        }

        [DataTestMethod]
        [DataRow(FieldAttributes.Private)]
        [DataRow(FieldAttributes.Public | FieldAttributes.Static)]
        public void JsonTypeWithPrivateOrStaticField_IsStillAJsonType(FieldAttributes fieldAccess)
        {
            ConverterContext context = ConverterTestHelpers.McsContext;
            TypeDefinition dto = JsonTypeFieldTests.CreateJsonType(context, fieldAccess);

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
