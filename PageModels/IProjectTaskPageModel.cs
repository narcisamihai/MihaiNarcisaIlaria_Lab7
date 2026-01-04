using CommunityToolkit.Mvvm.Input;
using MihaiNarcisaIlaria_Lab7.Models;

namespace MihaiNarcisaIlaria_Lab7.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}