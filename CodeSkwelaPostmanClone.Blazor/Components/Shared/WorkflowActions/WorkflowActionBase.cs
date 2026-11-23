using Microsoft.AspNetCore.Components;
using CoreShared = CodeSkwelaPostmanClone.Blazor.Shared;

namespace CodeSkwelaPostmanClone.Blazor.Components.Shared.WorkflowActions
{
    public class WorkflowActionBase : ComponentBase
    {
        private string? _response;
        protected string? _actionName;
        protected string? _moveActionHighlight;
        protected bool _isMoving, _isOtherActionMoving;
        private CoreShared.WorkflowAction _actionToMove;
        private int _actionToMoveIndex;
        
        [Inject]
        protected WorkflowActionState WorkflowActionState { get; set; }
        [Parameter]
        public virtual CoreShared.WorkflowAction? Action { get; set; }
        [Parameter]
        public EventCallback<string?> OnResponseOutput { get; set; }
        [Parameter]
        public EventCallback<CoreShared.WorkflowAction> OnDelete { get; set; }
        [Parameter]
        public EventCallback<CoreShared.WorkflowAction> OnMoveReceived { get; set; }
        [Parameter]
        public int Index { get; set; }
        [Parameter]
        public bool IsLast { get; set; }

        protected override void OnInitialized()
        {
            Action?.OnResponseOutput += DisplayResponse;
            WorkflowActionState.OnMoveAction += HandleMoveAction;
            WorkflowActionState.OnCancelMoveAction += HandleCancelMoveAction;
            WorkflowActionState.OnCompleteMoveAction += HandleCompleteMoveAction;
            _actionName = Action.Name;
        }

        private void HandleCompleteMoveAction()
        {
            _moveActionHighlight = string.Empty;
            _isOtherActionMoving = false;
            _isMoving = false;
            StateHasChanged();
        }

        private void HandleCancelMoveAction()
        {
            _moveActionHighlight = string.Empty;
            _isOtherActionMoving = false;
            StateHasChanged();
        }

        private void HandleMoveAction(CoreShared.WorkflowAction action, int index)
        {
            if (action != Action)
            {
                _actionToMove = action;
                _moveActionHighlight = "border-solid border-2 mud-border-success";
                _isOtherActionMoving = true;
                _actionToMoveIndex = index;
                StateHasChanged();
            }
            ;
        }

        protected async Task DisplayResponse(string? response)
        {
            _response = response;
            await OnResponseOutput.InvokeAsync(response);
        }

        protected async Task Delete()
        {
            await OnDelete.InvokeAsync(Action);
        }

        protected void MoveAction()
        {
            //highlight action
            _moveActionHighlight = "border-solid border-2 mud-border-error";
            _isMoving = true;
            WorkflowActionState.MoveAction(Action, Index);
        }

        protected void CancelMoveAction()
        {
            _moveActionHighlight = string.Empty;
            _isMoving = false;
            WorkflowActionState.CancelMoveAction();
        }

        protected async Task ReceiveMoveAction()
        {
            await OnMoveReceived.InvokeAsync(_actionToMove);
        }

        public bool ShowTopMoveButton()
        {
            if (_isOtherActionMoving)
            {
                if (Index < _actionToMoveIndex)
                {
                    return true;
                }
                else if (Index > _actionToMoveIndex)
                {
                    var isNotAdjacent = Index - _actionToMoveIndex > 1;
                    if (isNotAdjacent)
                        return true;
                }
            }

            return false;
        }
    }
}
