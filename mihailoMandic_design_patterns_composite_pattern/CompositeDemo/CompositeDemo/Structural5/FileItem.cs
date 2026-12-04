using System;
using System.Collections.Generic;
using System.Text;

namespace CompositeDemo.Structural5
{
    public class FileItem : FileSystemItem
    {
        private decimal FileBytes { get;  }
        public FileItem(string name, long fileBytes) : base(name)
        {
            FileBytes = fileBytes;
        }
        public override decimal GetSizeInKb()
        {
            return decimal.Divide(FileBytes, 1000);
        }
    
    }
}
