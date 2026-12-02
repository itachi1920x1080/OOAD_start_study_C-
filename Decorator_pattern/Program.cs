
using System;

interface IComponent
{
    string Operation();
}

class Component : IComponent 
{
 public string Operation()
    {
        return "I am walking ";
    }
}
class DecoratorA : IComponent
{
    IComponent component;
    public DecoratorA(IComponent c)
    {
        component = c;
    }
    public string Operation()
    {
        string s = component.Operation();
        s += "and listening to classic FM";
        return s;
    }
}

class DecoratorB: IComponent
{
    IComponent component;
    public string addedState = "past the coffee shop";
    public DecoratorB (IComponent c)
    {
        component = c;
    }
    public string Operation()
    {
        string s = component.Operation();
        s += "to school ";
        return s;
    }
    public string AddedBehavior()
    {
        return "and I bought a cappuccino";
    }
}
class DecoratorPattern
{
    static void Display (string s ,IComponent c)
    {
        Console.WriteLine(s + c.Operation());
    }

    static void Main()
    {
        Console.WriteLine("Decorator Pattern\n");
        IComponent component = new Component();
        Display("1. Basic component: ", component);
        Display("2. A-decorator: ", new DecoratorA(component));
        Display("3. B-decorator: ", new DecoratorB(component));
        Display("4. B-A-decorator: ", new DecoratorB(new DecoratorA(component)));
        DecoratorB b = new DecoratorB(new Component());
        Display("5. A-B-decorator: ", new DecoratorA(b));



        Console.WriteLine("\t\t\t" + b.addedState + b.AddedBehavior());
        Console.WriteLine("\n ");

    }

}


