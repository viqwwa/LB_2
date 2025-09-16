using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LB_2
{
    internal class Program
    {
        abstract class Document
        {
            protected string id, date;
            public Document(string id, string date)
            {
                this.id = id;
                this.date = date;
            }
            public abstract void output();
        }

        class Receipt : Document
        {
            protected double sum;
            public Receipt(string id, string date, double sum) : base(id, date)
            {
                this.sum = sum;
            }
            public override void output()
            {
                Console.WriteLine($"id: {id}; date: {date}; sum: {sum}");
            }
        }

        class ConsignmentNote : Document
        {
            protected string product;
            public ConsignmentNote(string id, string date, string product) : base(id, date)
            {
                this.product = product;
            }
            public override void output()
            {
                Console.WriteLine($"id: {id}; date: {date}; product: {product}");
            }
        }

        class Check : Document
        {
            protected string deadline;
            public Check(string id, string date, string deadline) : base(id, date)
            {
                this.deadline = deadline;
            }
            public override void output()
            {
                Console.WriteLine($"id: {id}; date: {date}; deadline: {deadline}");
            }
        }
        static void Main(string[] args)
        {
            Check check1 = new Check("12345", "11.09.25", "19.09.25");
            check1.output();
        }
    }
}
