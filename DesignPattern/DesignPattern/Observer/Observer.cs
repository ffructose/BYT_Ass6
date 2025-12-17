// In case you need some guidance: https://refactoring.guru/design-patterns/observer

namespace DesignPattern.Observer
{
    public class ConcreteObserver(string userName) : IObserver
    {
        // Your code goes here... make sure to add this features:
        //1. Allow to hold the observer's name (e.g. when user Adam wants to observe the subject)
        public string UserName { get; set; } = userName;

        //2. Creating the Observer
        // it's done already? ConcreteObserver user1 = new("Anurag");

        //3. Registering the Observer with the Subject
        public void AddSubscriber(Subject subject)
        {
            if (subject != null)
            {
                subject.RegisterObserver(this);
            }
            else throw new Exception("subject is null");
        }
        //4. Removing the Observer from the Subject
        public void RemoveSubscriber(Subject subject)
        {
            if (subject != null)
            {
                subject.RemoveObserver(this);
            }
            else throw new Exception("subject is null");
        }
        //5. Observer will get a notification from the Subject using the following Method
        public void Update(string availability)
        {
            if (availability != "Out of Stock" && availability != "Available")
            {
                throw new Exception("incorrect availability");
            }
            else
            {
                 Console.WriteLine("Dear "+ UserName + ", product you are interested is now " + availability);
            
            }
        }
    }
}
