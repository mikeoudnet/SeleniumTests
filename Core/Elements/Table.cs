namespace SeleniumTests.Core.Elements
{
    public abstract class Table : Element
    {
        public Table(string locator, string name) : base(locator, name) { }

        public abstract object GetRows();
    }
}
