using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Labb3_NET22.Infrastructure
{
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void Set<T>(ref T field, T value, [CallerMemberName] string? name=null)
        { if(!EqualityComparer<T>.Default.Equals(field,value)){ field=value; PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name)); } }
        protected void Raise([CallerMemberName] string? name=null) => PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
    }
}