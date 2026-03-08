using System.Collections.ObjectModel;

namespace DitchCode.MudClient.Models
{
    public abstract class TreeItemBase
    {
        public string Name { get; set; }
        public ObservableCollection<TreeItemBase> Children { get; set; }

        protected TreeItemBase()
        {
            Children = new ObservableCollection<TreeItemBase>();
        }

        protected TreeItemBase(string name) : this()
        {
            Name = name;
        }
    }
}
