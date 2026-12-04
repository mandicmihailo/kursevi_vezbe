using System;
using System.Collections.Generic;
using System.Text;

namespace CompositeDemo.Structural5
{
    public class FileSystemBuilder
    {
        public FileSystemBuilder(string rootDirectory)
        {
            Root = new DirectoryItem(rootDirectory);
            currentDirectory = Root;
        }

        public DirectoryItem Root { get; }
        private DirectoryItem currentDirectory;

        public DirectoryItem AddDirectory(string v)
        { 
            var dir = new DirectoryItem(v);
            currentDirectory.Add(dir);
            currentDirectory = dir;
            return dir;
        }

        public FileItem AddFile(string name, long filebytes)
        {
            var file = new FileItem(name, filebytes);
            currentDirectory.Add(file);
            return file; 
        }

        public DirectoryItem SetCurrentDirectory(string directoryName)
        {
            var dirStack = new Stack<DirectoryItem>();
            dirStack.Push(Root);
            while(dirStack.Any())
            {
                var current = dirStack.Pop();
                if(current.Name == directoryName)
                {
                    currentDirectory = current;
                    return currentDirectory;
                }

                foreach (var item in current.Items.OfType<DirectoryItem>())
                {
                        dirStack.Push(item);
                }
            }
            throw new Exception($"Directory name '{directoryName}'  not found in the file system.");
        }
    }
}
