using System.Dynamic;

namespace EventDecoratorApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public interface IEvent
        {
            string GetName();
            string GetSecurity();
            string GetCatering();
            string GetPhotography();

        }

        public class EventConcrete : IEvent
        {
            public string GetName()
            {
                return "This event name is: ";
            }
            public string GetSecurity()
            {
                return "Security team will be: ";
            }
            public string Catering()
            {
                return "The catering team is: ";
            }
            public string Photography()
            {
                return "The photographer will be: ";
            }

            public string GetCatering()
            {
                throw new NotImplementedException();
            }

            public string GetPhotography()
            {
                throw new NotImplementedException();
            }
        }

        public class EventDecorator : IEvent
        {
            private IEvent _event;

            public EventDecorator(IEvent event1)
            {
                event1 = _event;
            }

            public virtual string GetName()
            {
                return _event.GetName();
            }
            public virtual string GetSecurity()
            {
                return _event.GetSecurity();
            }
            public virtual string GetCatering()
            {
                return _event.GetCatering();
            }
            public virtual string GetPhotography()
            {
                return _event.GetPhotography();
            }
        }

        //public class WeddingDecorator : EventConcrete
        //{
        //    //public WeddingDecorator(IEvent event1) : base(event1)
        //    //{

        //    //}
        //    //public override string GetName()
        //    //{
        //    //    return base.GetName() + "Antonio's wedding" + base.GetSecurity() + "Team 12"
        //    //        + base.GetCatering() + "Lungi's Catering Service" + base.GetPhotography()
        //    //        + "Mandy Russell";
        //    }
        //}
    }
}
