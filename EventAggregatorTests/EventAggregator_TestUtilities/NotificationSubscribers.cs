// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IG.Lib.Events;

namespace IG.Tests.Events
{



    /// <summary>Test class that can be used used to publish notifications / events of type (<typeparamref name="TSender"/>, <typeparamref name="TEventArgs"/>),
    /// or of type (<see cref="object"/>, <typeparamref name="TEventArgs"/>), or of arbitrary custom types.</summary>
    /// <typeparam name="TSender">Sender type for default method <see cref="Publish(TSender, TEventArgs)"/> that publishes notifications.</typeparam>
    /// <typeparam name="TEventArgs">Event data type for methods <see cref="Publish(TSender, TEventArgs)"/> and <see cref="PublishPlain(object, TEventArgs)"/>
    /// that publish norifications of class-specified types.</typeparam>
    /// <seealso cref="ITestPublisher{TSender, TEventArgs}"/>
    public class TestSubscriber<TSender, TEventArgs, TFilterData> : GloballyIdentifiableTestUtil, 
            INotificationSubscriber<TSender, TEventArgs>,
            IHasEventAggregator
        where TSender : TestPublisher<TSender, TEventArgs>
        where TFilterData: class
    {

        public TestSubscriber(IEventAggregatorGeneric eventAggregator)
        {
            EventAggregator = eventAggregator;
        }

        public virtual IEventAggregatorGeneric EventAggregator { get; protected set; }

        /// <summary>Sets the event aggregator instance used by the current object for publishing notifications.</summary>
        /// <param name="eventAggregator">Event aggregator to be used.</param>
        /// <remarks>Thread safe.</remarks>
        protected virtual void SetEventAggregator(IEventAggregatorGeneric eventAggregator)
        {
            lock (Lock)
            {
                EventAggregator = eventAggregator;
            }
        }

        public void Publish(TSender sender, TEventArgs eventArgs)
        {
            CustomTypePublish<TSender, TEventArgs>(sender, eventArgs);
        }

        ///<inheritdoc/>
        public void PublishPlain(object sender, TEventArgs eventArgs)
        {
            CustomTypePublish<object, TEventArgs>(sender, eventArgs);
        }

        public virtual void CustomTypeHandler<TSenderCustSig, TEventArgsCustSig>(TSenderCustSig sender, TEventArgsCustSig eventArgs)
            where TSenderCustSig : class
        {
            lock (Lock)
            {
                if (ConsoleOutput)
                    Console.WriteLine($"Triggering custom event from {ToString()}: sender = {sender}(T:{typeof(TSenderCustSig).Name}); data = {eventArgs}(T:{typeof(TEventArgsCustSig).Name}).");
                if (EventAggregator == null)
                {
                    if (ConsoleOutput)
                        Console.WriteLine("  ERROR: Event aggregator to publish the notification is not specified.");
                    EventAggregator.PublishNotification(sender, eventArgs);
                }
            }
        }

        public override string ToString()
        {
            return $"{{{GetType().Name}: OID = {ObjectId}}}";
        }

    }




}
