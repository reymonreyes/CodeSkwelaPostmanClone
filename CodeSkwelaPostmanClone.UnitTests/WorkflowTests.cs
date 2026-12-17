using CodeSkwelaPostmanClone.Blazor.Shared;
using System;
using System.Collections.Generic;
using System.Text;

namespace CodeSkwelaPostmanClone.UnitTests
{
    public class WorkflowTests
    {
        [Fact]
        public void AddAction_ShouldAssignPositionToAction()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            // Act
            workflow.AddAction(action1);
            workflow.AddAction(action2);
            workflow.AddAction(action3);

            // Assert
            Assert.Equal(0, action1.Position);
            Assert.Equal(1, action2.Position);
            Assert.Equal(2, action3.Position);
        }

        [Fact]
        public void AddChildActions_ShouldAssignPositionToChildActions()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            var childAction1 = new WorkflowAction("Child Action 1");
            var childAction2 = new WorkflowAction("Child Action 2");
            action1.ChildActions.Add(childAction1);
            action1.ChildActions.Add(childAction2);
            // Act
            workflow.AddAction(action1);
            workflow.AddAction(action2);
            workflow.AddAction(action3);

            // Assert
            Assert.Equal(0, action1.Position);
            Assert.Equal(1, childAction1.Position);
            Assert.Equal(2, childAction2.Position);
            Assert.Equal(3, action2.Position);
            Assert.Equal(4, action3.Position);
        }        

        [Fact]
        public void RemoveAction_ShouldRemoveActionFromWorkflow()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            var action4 = new WorkflowAction("Action 4");
            var action5 = new WorkflowAction("Action 5");
            action1.ChildActions.Add(action4);
            action1.ChildActions.Add(action5);
            workflow.AddAction(action1);
            workflow.AddAction(action2);
            workflow.AddAction(action3);
            // Act
            workflow.RemoveAction(action2);
            workflow.RemoveAction(action4);
            // Assert
            Assert.DoesNotContain(action2, workflow.Actions);
            Assert.Equal(2, action5.Position);
        }
        
        [Fact]
        public void InsertAction_ShouldInsertActionBeforeTargetAction()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            var action4 = new WorkflowAction("Action 4");
            workflow.AddAction(action1);
            workflow.AddAction(action2);
            workflow.AddAction(action3);
            workflow.AddAction(action4);
            // Act
            workflow.InsertAction(action3, action1); // Insert action3 before action1
            // Assert
            Assert.Equal(0, action3.Position);

            workflow.InsertAction(action2, action4); // Insert action2 before action4           
            Assert.Equal(2, action2.Position);
        }

        [Fact]
        public void InsertAction_ShouldInsertActionBeforeTargetActionNestedList()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            var action4 = new WorkflowAction("Action 4");

            action1.ChildActions.Add(action2);
            workflow.AddAction(action1);            
            workflow.AddAction(action3);
            workflow.AddAction(action4);
            // Act
            workflow.InsertAction(action3, action2); // Insert action3 before action2
            // Assert
            Assert.Equal(1, action3.Position);

            //insert farther down the list
            var action5 = new WorkflowAction("Action 5");
            var action6 = new WorkflowAction("Action 6");
            var action7 = new WorkflowAction("Action 7");
            action4.ChildActions.Add(action5);
            action4.ChildActions.Add(action6);
            workflow.AddAction(action7);

            workflow.InsertAction(action7, action5); // Insert action7 before action5)
            Assert.Equal(4, action7.Position);
        }

        [Fact]
        public void InsertAction_ShouldInsertAsChildOfTargetAction()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            var action4 = new WorkflowAction("Action 4");

            workflow.AddAction(action1);
            workflow.AddAction(action2);
            workflow.AddAction(action3);
            workflow.AddAction(action4);

            // Act
            workflow.InsertAction(action3, action2, true); // Insert action3 child of action2
            workflow.InsertAction(action4, action2, true); // Insert action4 child of action2
            // Assert
            Assert.Equal(2, action3.Position);
            Assert.Equal(3, action4.Position);
        }

        [Fact]
        public void InsertAction_ShouldNotInsertActionBeforeItself()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            var action4 = new WorkflowAction("Action 4");
            workflow.AddAction(action1);
            workflow.AddAction(action2);
            workflow.AddAction(action3);
            workflow.AddAction(action4);
            // Act
            workflow.InsertAction(action3, action3); // Insert action3 before itself
            // Assert
            Assert.Equal(2, action3.Position);
        }

        [Fact]
        public void InsertAction_ShouldInsertActionAfterTargetAction()
        {
            // Arrange
            var workflow = new Workflow();
            var action1 = new WorkflowAction("Action 1");
            var action2 = new WorkflowAction("Action 2");
            var action3 = new WorkflowAction("Action 3");
            var action4 = new WorkflowAction("Action 4");
            workflow.AddAction(action1);
            workflow.AddAction(action2);
            workflow.AddAction(action3);
            workflow.AddAction(action4);
            // Act
            workflow.InsertAction(action1, action4, false, true); // Insert action1 after action4
            // Assert
            Assert.Equal(3, workflow.Actions.IndexOf(action1));
        }
    }
}
