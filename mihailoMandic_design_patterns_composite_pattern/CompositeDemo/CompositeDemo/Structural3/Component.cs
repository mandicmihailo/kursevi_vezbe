using System;
using System.Collections.Generic;
using System.Text;

namespace CompositeDemo.Structural3
{
    public abstract class Component
    {
        public Component(string name)
        {
            this.Name = name;
        }
       
        public string Name { get; set; }

        public abstract void PrimaryOperation(int depth);

        // i ovo da se izbaci jer ne treba 
        //public virtual void Add(Component c)
        //{
        //    throw new NotImplementedException();
        //}

        // i ovo da se izbaci jer ne treba 
        //public virtual void Remove(Component c)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
