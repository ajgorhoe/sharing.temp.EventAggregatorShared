// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using IG.Lib.Events;

namespace IG.Tests.Events
{

    /// <summary>Tests for <see cref="EventAggregatorGeneric"/> class.</summary>
    /// <remarks>In these tests, assertions are sometimes made also on preconditions, not only on things that
    /// individual test verifies. In such situations, assertion messages should start with "PRECOND:". This
    /// facilitates identification of root causes of failed tests. If several tests fail for a common bug, one 
    /// can quickly identify the tests whose subject can indicate the root cause (i.e., the one whose assertions
    /// do not fail on preconditions but rather the main assertion(s) fail).</remarks>
    [TestClass]
    public class EventAggregatorTests
    {

        [TestMethod]
        public void Subscription__Subscribed_SubscribedInterfaceObject_Receives_Notification()
        {
            IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
            TestPublisher<TestPublisher, WindowData> windowEventPublisher = new TestPublisher<TestPublisher, WindowData>(eventAggregator);
            TestSubscriber<TestPublisher, WindowData> windowEventSubscriber = new TestSubscriber<TestPublisher, WindowData>();
            // subscribe windowEventSubscriber's interface INotificationSubscriber<TestPublisher, WindowData>:
            var subscription = eventAggregator.SubscribeToNotifications<TestPublisher, WindowData>(windowEventSubscriber, null);
            Assert.IsNotNull(subscription, "PRECOND: Subscription did not succeed.");
            int numreceivedInitial = windowEventSubscriber.NumNotifications;
            // Send notification via windowEventPublisher:
            WindowData eventData = new WindowData("Notepad", 48759656, "Notepad");
            windowEventPublisher.Publish(windowEventPublisher, eventData);
            int numreceived = windowEventSubscriber.NumNotifications;  // current number of received notifications
            Assert.AreEqual(1, numreceived - numreceivedInitial);
            TestEventInfo lastEventInfo = windowEventSubscriber.GetNotification(-1);
            // Check that the last received notification (event handler invocation) received expected data:
            TestPublisher receivedSender = lastEventInfo.SenderObject as TestPublisher;
            Assert.IsNotNull(receivedSender);
            Assert.AreEqual(windowEventPublisher.ObjectId, receivedSender.ObjectId);
            WindowData receivedEventData = lastEventInfo.EventArgsObject as WindowData;
            Assert.IsNotNull(receivedEventData);
            Assert.AreEqual(eventData, receivedEventData);
        }

        [TestMethod]
        public void Subscription__Subscribed_SubscribedInterfaceObject_Without_Explicit_Types_Stated_Receives_Notification()
        {
            IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
            TestPublisher<TestPublisher, WindowData> windowEventPublisher = new TestPublisher<TestPublisher, WindowData>(eventAggregator);
            TestSubscriber<TestPublisher, WindowData> windowEventSubscriber = new TestSubscriber<TestPublisher, WindowData>();
            // subscribe windowEventSubscriber's interface INotificationSubscriber<TestPublisher, WindowData>:
            var subscription = eventAggregator.SubscribeToNotifications(windowEventSubscriber, null);
            Assert.IsNotNull(subscription, "PRECOND: Subscription did not succeed.");
            int numreceivedInitial = windowEventSubscriber.NumNotifications;
            // Send notification via windowEventPublisher:
            WindowData eventData = new WindowData("Notepad", 48759656, "Notepad");
            windowEventPublisher.Publish(windowEventPublisher, eventData);
            int numreceived = windowEventSubscriber.NumNotifications;  // current number of received notifications
            Assert.AreEqual(1, numreceived - numreceivedInitial);
            TestEventInfo lastEventInfo = windowEventSubscriber.GetNotification(-1);
            // Check that the last received notification (event handler invocation) received expected data:
            TestPublisher receivedSender = lastEventInfo.SenderObject as TestPublisher;
            Assert.IsNotNull(receivedSender);
            Assert.AreEqual(windowEventPublisher.ObjectId, receivedSender.ObjectId);
            WindowData receivedEventData = lastEventInfo.EventArgsObject as WindowData;
            Assert.IsNotNull(receivedEventData);
            Assert.AreEqual(eventData, receivedEventData);
        }

        [TestMethod]
        public void Subscription__Subscribed_Delegate_EventHandler_Receives_Notification()
        {
            IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
            TestPublisher<TestPublisher, WindowData> windowEventPublisher = new TestPublisher<TestPublisher, WindowData>(eventAggregator);
            TestSubscriber<TestPublisher, WindowData> windowEventSubscriber = new TestSubscriber<TestPublisher, WindowData>();
            // subscribe windowEventSubscriber's handler (subscription via delegate, instead of interface):
            var subscription = eventAggregator.SubscribeToNotifications<TestPublisher, WindowData>(windowEventSubscriber.HandleNotification, null);
            Assert.IsNotNull(subscription, "PRECOND: Subscription did not succeed.");
            int numreceivedInitial = windowEventSubscriber.NumNotifications;
            // Send notification via windowEventPublisher:
            WindowData eventData = new WindowData("Notepad", 48759656, "Notepad");
            windowEventPublisher.Publish(windowEventPublisher, eventData);
            int numreceived = windowEventSubscriber.NumNotifications;  // current number of received notifications
            Assert.AreEqual(1, numreceived - numreceivedInitial);
            TestEventInfo lastEventInfo = windowEventSubscriber.GetNotification(-1);
            // Check that the last received notification (event handler invocation) received expected data:
            TestPublisher receivedSender = lastEventInfo.SenderObject as TestPublisher;
            Assert.IsNotNull(receivedSender);
            Assert.AreEqual(windowEventPublisher.ObjectId, receivedSender.ObjectId);
            WindowData receivedEventData = lastEventInfo.EventArgsObject as WindowData;
            Assert.IsNotNull(receivedEventData);
            Assert.AreEqual(eventData, receivedEventData);
        }


        [TestMethod]
        public void Subscription__InterfaceSubscribed_InterfaceObject_Only_Exact_Type_Matched_Receives_Notification()
        {
            IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
            TestPublisher<TestPublisher, CityDataExtended> cityEventPublisher = new TestPublisher<TestPublisher, CityDataExtended>(eventAggregator);
            // Subscriber that exactly matches data types:
            TestSubscriber<TestPublisher, CityDataExtended> cityEventSubscriberExactDataType = new TestSubscriber<TestPublisher, CityDataExtended>();
            // subscribe cityEventSubscriberDerivedDataType's interface INotificationSubscriber<TestPublisher, CityDataExtended>:
            var subscriptionExactDataType = eventAggregator.SubscribeToNotifications<TestPublisher, CityDataExtended>(cityEventSubscriberExactDataType, null);
            Assert.IsNotNull(subscriptionExactDataType, "PRECOND: Subscription did not succeed.");
            // Subscriber that does NOT have exact type matching (event data type is base type of exact type; this would work in argument 
            // passing but not in subscription / dispatch:
            TestSubscriber<TestPublisher, CityData> cityEventSubscriberBaseDataType = new TestSubscriber<TestPublisher, CityData>();
            // subscribe cityEventSubscriber's interface INotificationSubscriber<TestPublisher, CityData>:
            var subscriptionBaseDataType = eventAggregator.SubscribeToNotifications<TestPublisher, CityData>(cityEventSubscriberBaseDataType, null);
            Assert.IsNotNull(subscriptionBaseDataType, "PRECOND: Subscription did not succeed.");
            // Send notification via cityEventPublisher:
            CityDataExtended eventDataExactType = new CityDataExtended("Graz", 3000000, 8.4);
            cityEventPublisher.Publish(cityEventPublisher, eventDataExactType);
            // Subscriber with EXACT TYPE MATCH should reeceive notification:
            TestEventInfo lastEventInfoExactDataType = cityEventSubscriberExactDataType.GetNotification(-1);
            Assert.IsNotNull(lastEventInfoExactDataType);
            // Subscriber WITHOUT EXACT TYPE MATCH should NOT reeceive notification:
            TestEventInfo testEventInfoFromBaseTypeSubscriber = cityEventSubscriberBaseDataType.GetNotification(-1);
            Assert.IsNull(testEventInfoFromBaseTypeSubscriber);
        }


        [TestMethod]
        public void Subscription_Unsubscribed_Delegate_EventHandler_Stops_Receiving_Notifications()
        {
            IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
            TestPublisher<TestPublisher, WindowData> windowEventPublisher = new TestPublisher<TestPublisher, WindowData>(eventAggregator);
            TestSubscriber<TestPublisher, WindowData> windowEventSubscriber = new TestSubscriber<TestPublisher, WindowData>();
            // subscribe windowEventSubscriber's handler (subscription via delegate, instead of interface):
            var subscription = eventAggregator.SubscribeToNotifications<TestPublisher, WindowData>(windowEventSubscriber.HandleNotification, null);
            Assert.IsNotNull(subscription, "PRECOND: Subscription did not succeed.");
            int numreceivedInitial = windowEventSubscriber.NumNotifications;
            // Send notification via windowEventPublisher:
            WindowData eventData = new WindowData("Notepad", 48759656, "Notepad");
            windowEventPublisher.Publish(windowEventPublisher, eventData);
            int numreceived = windowEventSubscriber.NumNotifications;  // current number of received notifications
            //Assert.AreEqual(1, numreceived - numreceivedInitial);
            // Verify that the list of received notifications maintained contins the one witth the specific event:
            Assert.IsTrue(windowEventSubscriber.ContainsNotificationByDataId(eventData.ObjectId),
                "PRECOND: After publishing the appropriate notification, subscriber has not received it.");
            //// Verify that the last received notification (event handler invocation) received expected data:
            //TestEventInfo lastEventInfo = windowEventSubscriber.GetNotification(-1);
            //WindowData receivedEventData = lastEventInfo.EventArgsObject as WindowData;
            //Assert.IsNotNull(receivedEventData, "PRECOND: Notification not received.");
            //Assert.AreEqual(eventData, receivedEventData, "PRECOND: Notification not received properly.");
            // Use Subscription object to unsubscribe the delegate:
            bool successful = eventAggregator.UnSubscribe(subscription as INotificationSubscription);
            Assert.IsTrue(successful, "The unsubscribe operation failed, which is not expected.");
            // Send notification via windowEventPublisher:
            WindowData eventDataAfterUnsubscribe = new WindowData("WordPad", 8397592, "WordPad");
            windowEventPublisher.Publish(windowEventPublisher, eventData);
            // Verify that the number of received notifications did not increase:
            int numreceivedAfterUnsubscribe = windowEventSubscriber.NumNotifications;  // current number of received notifications
            Assert.AreEqual(numreceived, numreceivedAfterUnsubscribe);
            // Subscriber contains information about the first notification received:
            Assert.IsTrue(windowEventSubscriber.ContainsNotificationByDataId(eventData.ObjectId),
                "PRECOND: After publishing the appropriate notification, subscriber has not received it.");
            // But it should not contain information about the second notification (identified by event data ID)
            // because it has unsubscribed from these notifications:
            Assert.IsFalse(windowEventSubscriber.ContainsNotificationByDataId(eventDataAfterUnsubscribe.ObjectId),
                "After unsubscribing, subscriber still received a notification sent after that.");
        }


        [TestMethod]
        public void Dispatch__Subscribed_Object_Can_Receive_Notifications_From_Multiple_Publishers()
        {
            IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
            TestPublisher<TestPublisher, WindowData> publisher1 = new TestPublisher<TestPublisher, WindowData>(eventAggregator);
            TestPublisher<TestPublisher, WindowData> publisher2 = new TestPublisher<TestPublisher, WindowData>(eventAggregator);
            TestSubscriber<TestPublisher, WindowData> subscriber = new TestSubscriber<TestPublisher, WindowData>();
            // subscribe subscriber's interface INotificationSubscriber<TestPublisher, WindowData>:
            var subscription = eventAggregator.SubscribeToNotifications<TestPublisher, WindowData>(subscriber, null);
            // Send a notification of matching sender & eventArgs types via publisher1:
            WindowData eventData1 = new WindowData("Notepad", 48759656, "Notepad");
            publisher1.Publish(publisher1, eventData1);
            // Send a notification of matching sender & eventArgs types via publisher2:
            WindowData eventData2 = new WindowData("Wordpad", 50794855, "Wordpad");
            publisher2.Publish(publisher2, eventData2);
            // Check that subscriber received both events:
            int numreceived = subscriber.NumNotifications;
            Assert.AreEqual(2, numreceived);
            // Since both notifications were synchronous, they should arrive in the same order as they were sent:
            TestEventInfo eventInfo1 = subscriber.GetNotification(0);
            WindowData receivedEventData1 = eventInfo1.EventArgsObject as WindowData;
            Assert.AreEqual(eventData1, receivedEventData1);
            TestEventInfo eventInfo2 = subscriber.GetNotification(1);
            WindowData receivedEventData2 = eventInfo2.EventArgsObject as WindowData;
            Assert.AreEqual(eventData2, receivedEventData2);
        }


        [TestMethod]
        public void Dispatch__Multiple_Subscribed_Objects_Can_Receive_Same_Notifications()
        {
            IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
            TestPublisher<TestPublisher, WindowData> publisher = new TestPublisher<TestPublisher, WindowData>(eventAggregator);
            TestSubscriber<TestPublisher, WindowData> subscriber1 = new TestSubscriber<TestPublisher, WindowData>();
            TestSubscriber<TestPublisher, WindowData> subscriber2 = new TestSubscriber<TestPublisher, WindowData>();
            // subscribe both subscribers to this type of events:
            var subscription1 = eventAggregator.SubscribeToNotifications<TestPublisher, WindowData>(subscriber1, null);
            var subscription2 = eventAggregator.SubscribeToNotifications<TestPublisher, WindowData>(subscriber2, null);
            // Send a notification of matching sender & eventArgs types via publisher:
            WindowData eventData = new WindowData("Notepad", 48759656, "Notepad");
            publisher.Publish(publisher, eventData);
            // Verify that both subscribers received the notification:
            int numreceived1 = subscriber1.NumNotifications;
            Assert.AreEqual(1, numreceived1);
            int numreceived2 = subscriber2.NumNotifications;
            Assert.AreEqual(1, numreceived2);
            // Also verify that the received notification data is the same for both subscribers (it was a single 
            // originating notification):
            TestEventInfo eventInfo1 = subscriber1.GetNotification(0);
            WindowData receivedEventData1 = eventInfo1.EventArgsObject as WindowData;
            TestEventInfo eventInfo2 = subscriber2.GetNotification(0);
            WindowData receivedEventData2 = eventInfo2.EventArgsObject as WindowData;
            Assert.AreEqual(eventData, receivedEventData1);
            Assert.AreEqual(eventData, receivedEventData2);
        }


        //[TestMethod]
        //public void Filtering__Subscriber_Can_Subscribe_to_Filtered_Notifications()
        //{
        //    IEventAggregatorGeneric eventAggregator = new EventAggregatorGeneric();
        //    TestPublisher<TestPublisher, CityDataExtended> publisher = new TestPublisher<TestPublisher, CityDataExtended>(eventAggregator);
        //    TestSubscriber<TestPublisher, CityDataExtended> subscriber = new TestSubscriber<TestPublisher, CityDataExtended>();
        //    // Define a filter to define which (type-) matching notifications should be actually sent to this subscriber:
        //    CityFilterData filterData = new CityFilterData();
        //    filterData.MaxInhabitants = 1000000;
        //    var filter = new CityFilterExtended(filterData);
        //    // subscribe subscriber's interfacemethod, with notification filter provided:
        //    var subscription = eventAggregator.SubscribeToNotifications<TestPublisher, CityDataExtended>(subscriber, filter);
        //    Assert.IsNotNull(subscription, "Subscription did not succeed.");
        //    // Subscriber that does NOT have exact type matching (event data type is base type of exact type; this would work in argument 
        //    // passing but not in subscription / dispatch:
        //    // Send notification via publisher:
        //    CityDataExtended eventDataExactType = new CityDataExtended("Graz", 3000000, 8.4);
        //    publisher.Publish(publisher, eventDataExactType);
        //    // Subscriber with EXACT TYPE MATCH should reeceive notification:
        //    TestEventInfo lastEventInfoExactDataType = subscriber.GetNotification(-1);
        //    Assert.IsNotNull(lastEventInfoExactDataType);
        //}


        //[TestMethod]
        //public void A0_EventAggregatorTest1()
        //{
        //}

    }
}
