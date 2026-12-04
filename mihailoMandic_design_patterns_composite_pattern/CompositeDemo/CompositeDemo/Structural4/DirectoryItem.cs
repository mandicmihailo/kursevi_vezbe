using System;
using System.Collections.Generic;
using System.Text;

namespace CompositeDemo.Structural4
{
    public class DirectoryItem : FileSystemItem
    {
        private List<FileSystemItem> Items = new List<FileSystemItem>();
        public DirectoryItem(string name) : base(name)
        {
        }

        public void Add(FileSystemItem item)
        {
            Items.Add(item);
        }
        public void Remove(FileSystemItem item)
        {
            Items.Remove(item);
        }


        override public decimal GetSizeInKb()
        {
            return Items.Sum(item => item.GetSizeInKb());
        }
    }
}
