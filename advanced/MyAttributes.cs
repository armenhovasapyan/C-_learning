namespace DotNetDocker;

public class MyAttributes
{
    public static void Testing()
    {
        object[] attributeObjectArray = typeof(Player).GetCustomAttributes(typeof(IsObjectTypeAttribute), false);
        IsObjectTypeAttribute isObjectTypeAttribute = (IsObjectTypeAttribute) attributeObjectArray[0];
        Console.WriteLine(isObjectTypeAttribute.GetObjectType());
    }

    [IsObjectType(ObjectType.Unit)]
    public class Player{}

    public enum ObjectType
    {
        Unit,
        Object,
        Prop
    }

    public class IsObjectTypeAttribute : System.Attribute
    {
        private ObjectType objectType;

        public IsObjectTypeAttribute(ObjectType objectType)
        {
            this.objectType = objectType;
        }

        public ObjectType GetObjectType()
        {
            return objectType;
        }
    }
}
