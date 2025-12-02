using CommunityToolkit.Mvvm.Input;
using GuessTheNumber.Models;

namespace GuessTheNumber.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}