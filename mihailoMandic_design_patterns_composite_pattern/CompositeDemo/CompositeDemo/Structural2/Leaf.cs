using System;
using System.Collections.Generic;
using System.Text;

namespace CompositeDemo.Structural2
{
    public class Leaf : Component
    {
        public Leaf(string name) : base(name)
        {
        }


        //tako da je opcija bila koja je bolja da u natklasu stavimo virtual umesto babstract
        //public override void Add(Component c)
        //{
        //    // na ovaj nacin je jedan nacin od resavanja problema da li je leaf ili composite -- leaf ne moze imati kolekciju, samo composite moze -- i onda dobije exception -- ali zato ispravljamo dalje metodu
        //    //ali to vodi konfuziji
        //    //throw new NotImplementedException();

        //}

        //tako da je opcija bila koja je bolja da u natklasu stavimo virtual umesto babstract
        //public override void Remove(Component c)
        //{
        //    throw new NotImplementedException();
        //}
        public override void PrimaryOperation(int depth)
        {
            Console.WriteLine(new String('-', depth) + Name);
        }
    
    }
}
