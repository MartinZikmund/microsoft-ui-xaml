// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System;
using Common;
using Microsoft.UI.Xaml.Tests.MUXControls.InteractionTests.Infra;
using Microsoft.UI.Xaml.Tests.MUXControls.InteractionTests.Common;
using System.Collections.Generic;

using WEX.TestExecution;
using WEX.TestExecution.Markup;
using WEX.Logging.Interop;

using Microsoft.Windows.Apps.Test.Automation;
using Microsoft.Windows.Apps.Test.Foundation;
using Microsoft.Windows.Apps.Test.Foundation.Controls;
using Microsoft.Windows.Apps.Test.Foundation.Patterns;
using Microsoft.Windows.Apps.Test.Foundation.Waiters;
using Windows.Media.Core;

namespace Microsoft.UI.Xaml.Tests.MUXControls.InteractionTests
{
    [TestClass]
    public class ItemContainerTests
    {
        [ClassInitialize]
        [TestProperty("RunAs", "User")]
        [TestProperty("Classification", "Integration")]
        [TestProperty("Platform", "Any")]
        [TestProperty("MUXControlsTestSuite", "SuiteB")]
        public static void ClassInitialize(TestContext testContext)
        {
            TestEnvironment.Initialize(testContext);
        }

        public void TestCleanup()
        {
            TestCleanupHelper.Cleanup();
        }

#if MUX_PRERELEASE
        [TestMethod]
        [TestProperty("Description", "Verify ItemInvoked via mouse")]
        [TestProperty("Ignore", "True")] // Bug 45606616
        public void ItemContainerSelectionMouse()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                InputHelper.LeftClick(routedEventsItemContainer);

                Verify.AreEqual(IsItemContainerSelected(), "True");
            }
        }

        [TestMethod]
        [TestProperty("Ignore", "True")] // Bug 45606616
        [TestProperty("Description", "Verify ItemInvoked via tap")]
        public void ItemContainerSelectionTap()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                InputHelper.Tap(routedEventsItemContainer);

                Verify.AreEqual(IsItemContainerSelected(), "True");
            }
        }

        [TestMethod]
        [TestProperty("Description", "Verify ItemInvoked via Enter key")]
        [TestProperty("Ignore", "True")] // Bug 45606616
        public void ItemContainerSelectionEnterKey()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                routedEventsItemContainer.SetFocus();

                KeyboardHelper.PressKey(Key.Enter);

                Verify.AreEqual(IsItemContainerSelected(), "True");
            }
        }

        [TestMethod]
        [TestProperty("Description", "Verify ItemInvoked via Space key")]
        [TestProperty("Ignore", "True")] // Bug 45606616
        public void ItemContainerSelectionSpaceKey()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                routedEventsItemContainer.SetFocus();

                KeyboardHelper.PressKey(Key.Space);

                Verify.AreEqual(IsItemContainerSelected(), "True");
            }
        }
#endif

        [TestMethod]
        [TestProperty("Description", "Verify CanUserSelect == UserCannotSelect disabled selection")]
        public void ItemContainerCanUserSelect()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                Log.Comment("Retrieving CanUserSelectComboBox");
                ComboBox canUserSelectComboBox = new ComboBox(FindElement.ById("CanUserSelectComboBox"));
                Verify.IsNotNull(canUserSelectComboBox, "Verifying that CanUserSelectComboBox was found");

                Log.Comment("Changing CanUserSelectComboBox selection to 'UserCannotSelect'");
                canUserSelectComboBox.SelectItemByName("UserCannotSelect");
                Log.Comment("Selection is now {0}", canUserSelectComboBox.Selection[0].Name);

                InputHelper.LeftClick(routedEventsItemContainer);

                Verify.AreEqual(IsItemContainerSelected(), "False");
            }
        }

        [TestMethod]
        [TestProperty("Description", "Verify ItemContainer visual state does not get stuck in the pressed state after the mouse is released outside the container. Regression test for Bug 53343473.")]
        public void ItemContainerVisualStateNotStuckPressedAfterMouseReleasedOutside()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                Log.Comment("Retrieving CurrentVisualStateTextBlock");
                var currentVisualStateTextBlock = new Edit(FindElement.ById("CurrentVisualStateTextBlock"));
                Verify.IsNotNull(currentVisualStateTextBlock, "Verifying that CurrentVisualStateTextBlock was found");

                Log.Comment("Retrieving CanUserSelectComboBox");
                ComboBox canUserSelectComboBox = new ComboBox(FindElement.ById("CanUserSelectComboBox"));
                Verify.IsNotNull(canUserSelectComboBox, "Verifying that CanUserSelectComboBox was found");

                Log.Comment("Changing CanUserSelectComboBox selection to 'UserCannotSelect' so pressing does not select the container, isolating the Pressed visual state.");
                canUserSelectComboBox.SelectItemByName("UserCannotSelect");
                Wait.ForIdle();

                Log.Comment("Move the mouse over the ItemContainer.");
                InputHelper.MoveMouse(routedEventsItemContainer, 0, 0);
                Wait.ForIdle();
                Verify.AreEqual("UnselectedPointerOver", currentVisualStateTextBlock.GetText());

                Log.Comment("Press the left mouse button on the ItemContainer.");
                InputHelper.LeftMouseButtonDown(routedEventsItemContainer);
                Wait.ForIdle();
                Verify.AreEqual("UnselectedPressed", currentVisualStateTextBlock.GetText());

                Log.Comment("While still pressed, move the mouse outside the ItemContainer.");
                InputHelper.MoveMouse(routedEventsItemContainer, routedEventsItemContainer.BoundingRectangle.Width, routedEventsItemContainer.BoundingRectangle.Height);
                Wait.ForIdle();

                Log.Comment("Verify the ItemContainer left the Pressed state as soon as the mouse exited its bounds.");
                Verify.AreEqual("UnselectedNormal", currentVisualStateTextBlock.GetText());

                Log.Comment("Release the left mouse button while outside the ItemContainer.");
                InputHelper.LeftMouseButtonUp(routedEventsItemContainer, routedEventsItemContainer.BoundingRectangle.Width, routedEventsItemContainer.BoundingRectangle.Height);
                Wait.ForIdle();

                Log.Comment("Move the mouse back over the ItemContainer.");
                InputHelper.MoveMouse(routedEventsItemContainer, 0, 0);
                Wait.ForIdle();

                Log.Comment("Verify the ItemContainer is in the PointerOver state and did not get stuck in the Pressed state.");
                Verify.AreEqual("UnselectedPointerOver", currentVisualStateTextBlock.GetText());
            }
        }

        [TestMethod]
        [TestProperty("Description", "Verify ItemContainer visual state returns to PointerOver, and not Normal, after a mouse press and release inside the container.")]
        public void ItemContainerVisualStateAfterMousePressAndReleaseInside()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                Log.Comment("Retrieving CurrentVisualStateTextBlock");
                var currentVisualStateTextBlock = new Edit(FindElement.ById("CurrentVisualStateTextBlock"));
                Verify.IsNotNull(currentVisualStateTextBlock, "Verifying that CurrentVisualStateTextBlock was found");

                Log.Comment("Retrieving CanUserSelectComboBox");
                ComboBox canUserSelectComboBox = new ComboBox(FindElement.ById("CanUserSelectComboBox"));
                Verify.IsNotNull(canUserSelectComboBox, "Verifying that CanUserSelectComboBox was found");

                Log.Comment("Changing CanUserSelectComboBox selection to 'UserCannotSelect' so pressing does not select the container, isolating the Pressed visual state.");
                canUserSelectComboBox.SelectItemByName("UserCannotSelect");
                Wait.ForIdle();

                Log.Comment("Move the mouse over the ItemContainer.");
                InputHelper.MoveMouse(routedEventsItemContainer, 0, 0);
                Wait.ForIdle();
                Verify.AreEqual("UnselectedPointerOver", currentVisualStateTextBlock.GetText());

                Log.Comment("Press the left mouse button on the ItemContainer.");
                InputHelper.LeftMouseButtonDown(routedEventsItemContainer);
                Wait.ForIdle();
                Verify.AreEqual("UnselectedPressed", currentVisualStateTextBlock.GetText());

                Log.Comment("Release the left mouse button without ever leaving the ItemContainer.");
                InputHelper.LeftMouseButtonUp(routedEventsItemContainer);
                Wait.ForIdle();

                Log.Comment("Verify the ItemContainer went back to the PointerOver state - the mouse is still over it - and not to the Normal state.");
                Verify.AreEqual("UnselectedPointerOver", currentVisualStateTextBlock.GetText());
            }
        }

        [TestMethod]
        [TestProperty("Description", "Verify a touch contact leaving the ItemContainer does not clear the unrelated mouse pointer-over state. Regression test for GitHub issue 11067.")]
        public void ItemContainerMousePointerOverSurvivesTouchTap()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                Log.Comment("Retrieving CurrentVisualStateTextBlock");
                var currentVisualStateTextBlock = new Edit(FindElement.ById("CurrentVisualStateTextBlock"));
                Verify.IsNotNull(currentVisualStateTextBlock, "Verifying that CurrentVisualStateTextBlock was found");

                Log.Comment("Retrieving CanUserSelectComboBox");
                ComboBox canUserSelectComboBox = new ComboBox(FindElement.ById("CanUserSelectComboBox"));
                Verify.IsNotNull(canUserSelectComboBox, "Verifying that CanUserSelectComboBox was found");

                Log.Comment("Changing CanUserSelectComboBox selection to 'UserCannotSelect' so tapping does not select the container, isolating the pointer-over visual state.");
                canUserSelectComboBox.SelectItemByName("UserCannotSelect");
                Wait.ForIdle();

                Log.Comment("Move the mouse over the ItemContainer.");
                InputHelper.MoveMouse(routedEventsItemContainer, 0, 0);
                Wait.ForIdle();
                Verify.AreEqual("UnselectedPointerOver", currentVisualStateTextBlock.GetText());

                Log.Comment("Tap the ItemContainer with touch while the mouse is still hovering over it. The touch contact enters and then leaves the container.");
                InputHelper.Tap(routedEventsItemContainer);
                Wait.ForIdle();

                // The touch contact leaving raises PointerExited for the touch pointer only. That must not discard the
                // mouse pointer-over state, which no mouse event has cleared - the mouse never moved.
                Log.Comment("Verify the ItemContainer is still in the PointerOver state, because the mouse never left it.");
                Verify.AreEqual("UnselectedPointerOver", currentVisualStateTextBlock.GetText());
            }
        }

#if MUX_PRERELEASE
        [TestMethod]
        [TestProperty("Description", "Verify ItemContainer does not raise ItemInvoked for a mouse release that happens outside the container.")]
        public void ItemContainerItemInvokedNotRaisedWhenMouseReleasedOutside()
        {
            using (var setup = new TestSetupHelper(new[] { "ItemContainer Tests", "navigateToSummary" }))
            {
                Log.Comment("Retrieving RoutedEventsItemContainer");
                var routedEventsItemContainer = FindElement.ById("RoutedEventsItemContainer");
                Verify.IsNotNull(routedEventsItemContainer, "Verifying that RoutedEventsItemContainer was found");

                Log.Comment("Move the mouse over the ItemContainer.");
                InputHelper.MoveMouse(routedEventsItemContainer, 0, 0);
                Wait.ForIdle();

                Log.Comment("Press the left mouse button on the ItemContainer. This raises the PointerPressed-triggered ItemInvoked.");
                InputHelper.LeftMouseButtonDown(routedEventsItemContainer);
                Wait.ForIdle();

                // ItemContainer can raise ItemInvoked up to three times for a single full click - once for the
                // PointerPressed trigger, once for the PointerReleased trigger and once for the Tap trigger - so the
                // counter is only ever compared against its own prior value, never against an absolute total.
                int itemInvokedCountAfterPress = ItemInvokedCount();
                Verify.IsTrue(itemInvokedCountAfterPress > 0, "Verifying that pressing inside the ItemContainer raised ItemInvoked at least once");

                Log.Comment("While still pressed, move the mouse outside the ItemContainer.");
                InputHelper.MoveMouse(routedEventsItemContainer, routedEventsItemContainer.BoundingRectangle.Width, routedEventsItemContainer.BoundingRectangle.Height);
                Wait.ForIdle();

                Log.Comment("Release the left mouse button while outside the ItemContainer.");
                InputHelper.LeftMouseButtonUp(routedEventsItemContainer, routedEventsItemContainer.BoundingRectangle.Width, routedEventsItemContainer.BoundingRectangle.Height);
                Wait.ForIdle();

                // Because no pointer capture is taken, the release outside the bounds is routed to whatever is
                // under the pointer instead of to this ItemContainer, and even if it did reach it, the exit
                // already cleared the pressed bits so OnPointerReleased would bail out at its entry guard.
                Log.Comment("Verify no additional ItemInvoked was raised by the release outside the ItemContainer.");
                Verify.AreEqual(itemInvokedCountAfterPress, ItemInvokedCount(), "Verifying that the ItemInvoked count did not change during the move out and release");
            }
        }

        private int ItemInvokedCount()
        {
            Log.Comment("Retrieving ItemInvokedEventTextBlock");
            Edit itemInvokedEventTextBlock = new Edit(FindElement.ById("ItemInvokedEventTextBlock"));
            Verify.IsNotNull(itemInvokedEventTextBlock, "Verifying that ItemInvokedEventTextBlock was found");

            string itemInvokedText = itemInvokedEventTextBlock.GetText();
            Log.Comment("ItemInvoked count: '{0}'", itemInvokedText);

            return string.IsNullOrEmpty(itemInvokedText) ? 0 : (int)double.Parse(itemInvokedText);
        }
#endif

        private string IsItemContainerSelected()
        {
            Log.Comment("Retrieving btnGetIsSelected");
            Button btnGetIsSelected = new Button(FindElement.ById("btnGetIsSelected"));
            Verify.IsNotNull(btnGetIsSelected, "Verifying that btnGetIsSelected was found");

            Log.Comment("Retrieving IsSelectedTextBlock");
            Edit isSelectedTextBlock = new Edit(FindElement.ById("IsSelectedTextBlock"));
            Verify.IsNotNull(isSelectedTextBlock, "Verifying that IsSelectedTextBlock was found");

            btnGetIsSelected.Invoke();
            Wait.ForIdle();

            return isSelectedTextBlock.GetText();
        }
    }
}
