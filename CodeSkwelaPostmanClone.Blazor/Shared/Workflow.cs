using CodeSkwelaPostmanClone.Blazor.Components.Pages;
using CodeSkwelaPostmanClone.Blazor.Core.Entities;
using MudBlazor;
using System.Collections;

namespace CodeSkwelaPostmanClone.Blazor.Shared
{
    public class Workflow : IEnumerable<WorkflowAction>
    {
        private List<WorkflowAction> _actions = new List<WorkflowAction>();

        public void AddAction(WorkflowAction action)
        {            
            _actions.Add(action);
            CalculatePositions();
        }

        public List<WorkflowAction> Actions { get{ return _actions; }}

        public async Task Run()
        {
            foreach (var action in _actions)
            {
                await action.Run(null);
            }            
        }
        
        public IEnumerator<WorkflowAction> GetEnumerator()
        {
            return _actions.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void CalculatePositions()
        {
            var position = 0;
            foreach (var action in _actions)
            {
                var actionsQ = new Queue<WorkflowAction>();
                actionsQ.Enqueue(action);
                while (actionsQ.Count > 0)
                {
                    var currentAction = actionsQ.Dequeue();
                    currentAction.Position = position;

                    foreach (var childAction in currentAction.ChildActions)
                    {
                        actionsQ.Enqueue(childAction);
                    }

                    position++;
                }
            }            
        }

        public void RemoveAction(WorkflowAction targetAction)
        {
            var parentList = _actions;
            var actionsQ = new Queue<WorkflowAction>();

            foreach (var action in _actions)
            {
                actionsQ.Enqueue(action);
                while (actionsQ.Count > 0)
                {
                    var currentAction = actionsQ.Dequeue();
                    if (currentAction == targetAction)
                    {
                        parentList.Remove(targetAction);
                        return;
                    }

                    if (currentAction.ChildActions.Count > 0)
                    {
                        parentList = currentAction.ChildActions;
                        foreach (var childAction in currentAction.ChildActions)
                        {
                            actionsQ.Enqueue(childAction);
                        }
                    }
                }

                parentList = _actions;
            }
        }

        //insert sourceAction before targetAction in the same parent list unless isChild is true, in which case sourceAction will be added as a child of targetAction
        public void InsertAction(WorkflowAction sourceAction, WorkflowAction targetAction, bool isChild = false)
        {
            if(sourceAction == targetAction)
                return;

            RemoveAction(sourceAction);
            var parentList = _actions;
            var actionsQ = new Queue<WorkflowAction>();
            var targetIndex = 0;

            foreach (var action in _actions)
            {
                actionsQ.Enqueue(action);
                
                while (actionsQ.Count > 0)
                {
                    var currentAction = actionsQ.Dequeue();
                    if (currentAction == targetAction)
                    {
                        if (isChild)
                        {
                            currentAction.ChildActions.Add(sourceAction);
                        }
                        else
                        {
                            parentList.Insert(targetIndex, sourceAction);
                        }

                        CalculatePositions();

                        return;
                    }
                    if (currentAction.ChildActions.Count > 0)
                    {
                        parentList = currentAction.ChildActions;
                        targetIndex = 0;

                        foreach (var childAction in currentAction.ChildActions)
                        {
                            actionsQ.Enqueue(childAction);
                        }
                    }
                    else
                        targetIndex++;
                }

                parentList = _actions;
            }
        }        

        public int Count { get { return _actions.Count; } }
    }

    public class WorkflowAction : IWorkflowAction
    {
        private List<WorkflowAction> _childActions = new List<WorkflowAction>();
        public List<WorkflowAction> ChildActions { get; set; } = new List<WorkflowAction>();
        public Func<string?, Task> OnResponseOutput { get; set; }

        public WorkflowAction(string name, Func<string?, Task> callback = null)
        {
            Name = name;
            OnResponseOutput += callback;
        }

        public string Name { get; set; }
        public int Position { get; set; }

        public virtual Task<string?> Run(string? parameters)
        {
            return null;
        }      
    }    

    public interface IWorkflowAction
    {
        Task<string?> Run(string? parameters);
    }    
}
