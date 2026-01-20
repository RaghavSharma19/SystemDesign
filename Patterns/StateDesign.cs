using System.Runtime.Serialization;
using Microsoft.VisualBasic;

namespace StateDesignPattern
{
    public interface IOrderContext
    {
        public void Handle(OrderContext od);
    }

    public class CreatedState : IOrderContext
    {
        private OrderContext _od;

        public void Handle(OrderContext od)
        {
            Console.WriteLine("ORDER CREATED");
            od.SetState(new ShippedState());
        }
    }

    public class ShippedState : IOrderContext
    {
        private OrderContext _od;
        public void Handle(OrderContext od)
        {
            Console.WriteLine("ORDER SHIPPED");
            od.SetState(new DeliveredState());
        }
    }

    public class DeliveredState : IOrderContext
    {
        private OrderContext _od;
        public void Handle(OrderContext od) => Console.WriteLine("ORDER DELIVERED");
    }

    public class OrderContext
    {
        private IOrderContext _state;

        public OrderContext(IOrderContext state)
        {
            _state = state;
        }

        public void SetState(IOrderContext state)
        {
            _state = state;
        }

        public void Process()
        {
            _state.Handle(this);
        }
    }



    public static class Program
    {
        static void Main80980980(string[] args)
        {

            var order = new OrderContext(new CreatedState());

            order.Process();
            order.Process();
            order.Process();

        }

    }




}