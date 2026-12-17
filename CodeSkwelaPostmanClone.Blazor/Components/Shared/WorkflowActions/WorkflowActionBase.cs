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
        protected CoreShared.WorkflowAction _actionToMove;
        private int _actionToMoveIndex;
        private int _actionToMovePosition;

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
        public bool IsLast { get; set; }
        [CascadingParameter]
        public CoreShared.Workflow? Workflow { get; set; }

        protected override void OnInitialized()
        {
            Action?.OnResponseOutput += DisplayResponse;
            WorkflowActionState.OnMoveAction += HandleOnMoveAction;
            WorkflowActionState.OnCancelMoveAction += HandleCancelMoveAction;
            WorkflowActionState.OnCompleteMoveAction += HandleCompleteMoveAction;            
            _actionName = Action.Name;
        }

        protected void HandleCompleteMoveAction()
        {
            _moveActionHighlight = string.Empty;
            _isOtherActionMoving = false;
            _isMoving = false;
            _actionToMove = null;
        }

        private void HandleCancelMoveAction()
        {
            _moveActionHighlight = string.Empty;
            _isOtherActionMoving = false;
            StateHasChanged();
        }

        protected void HandleOnMoveAction(CoreShared.WorkflowAction action, int position)
        {
            if (action != Action)
            {
                _actionToMove = action;
                _moveActionHighlight = "border-solid border-2 mud-border-success";
                _isOtherActionMoving = true;
                _actionToMoveIndex = position;
                _actionToMovePosition = position;
                StateHasChanged();
            }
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
            WorkflowActionState.MoveAction(Action, Action.Position);
        }

        protected void CancelMoveAction()
        {
            _moveActionHighlight = string.Empty;
            _isMoving = false;
            WorkflowActionState.CancelMoveAction();
        }

        protected async Task ReceiveMoveAction(bool isChild = false, bool toEndOfList = false)
        {
            Workflow?.InsertAction(_actionToMove, Action, isChild, toEndOfList);
            WorkflowActionState.CompleteMoveAction();
        }

        public bool ShowTopMoveButton()
        {
            if (_isOtherActionMoving)
            {
                var isNextToSource = (Action.Position - _actionToMove.Position) == 1;

                if (Action.Position != _actionToMove.Position && !isNextToSource)
                    return true;
            }

            return false;
        }        
    }
}
