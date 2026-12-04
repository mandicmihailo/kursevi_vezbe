using System;
using System.Collections.Generic;
using System.Text;

namespace CompositeDemo.Structural5
{
    public abstract class FileSystemItem
    {
        public FileSystemItem(string name)
        {
            this.Name = name;
        }
        
        public string Name { get; }
        public abstract decimal GetSizeInKb();


    }
}
