using System;
using System.Collections.Generic;
using System.Text;

namespace CompositeDemo.Structural2
{
    internal class Composite : Component
    {
        private List<Component> _children = new List<Component>();
        public Composite(string name) : base(name)
        {
        }

        public  void Add(Component c)
        {
            _children.Add(c);
        }
        public  void Remove(Component c)
        {
            _children.Remove(c);
        }
        public override void PrimaryOperation(int depth)
        {
            Console.WriteLine(new String('-', depth) + Name);
            foreach (Component component in _children)
            {
                component.PrimaryOperation(depth + 2);
            }
        }
    }
}
