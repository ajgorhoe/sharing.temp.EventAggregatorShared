// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Text;

namespace IG.Lib.Events
{


    // Remark: ValueTuple<Type, Type, Type> is efficient to use as access key for subscriptions because it is a value type and it implements 
    // properly the IEquatable<T> interface and GetHashCode(). Though not immutable, its elements are copied on assignment (not just referenc
    // is assigned, which would make possible to change the key after using it when passed via variable).
    // See e.g. this blog: https://montemagno.com/optimizing-c-struct-equality-with-iequatable/
    // Or: https://stackoverflow.com/questions/53831071/are-valuetuples-suitable-as-dictionary-keys

    /// <summary>Generic event aggregator.</summary>
#if VALUETUPLE_AVAILABLE
    public class EventAggregatorGeneric : EventAggregatorGeneric<(Type, Type, Type)>
    {
        protected override (Type, Type, Type) CreateKey(Type senderType, Type eventArgsType, Type filterType)
        {
            return (senderType, eventArgsType, filterType);
        }
    }

#else
    public class EventAggregatorGeneric: EventAggregatorGeneric<EventTypeKey>
    {
        protected override EventTypeKey CreateKey(Type senderType, Type eventArgsType, Type filterType)
        {
            return new EventTypeKey(senderType, eventArgsType, filterType);
        }
    }

#endif


    //public abstract class EventAggregatorGeneric<TKey>: EventAggregatorGenericBase<TKey>
    //{

    //    protected virtual Dictionary<TKey, INotificationSubscription> Subscriptions { get; } = new Dictionary<TKey, INotificationSubscription>();

    //}


    /// <summary>Base class for implementations of <see cref="IEventAggregatorGeneric"/> with different type of keys (<typeparamref name="TKey"/>)
    /// used to access event subscriptions. This was necessary because normally a <see cref="ValueTuple{Type, Type, Type}"/>  would be used, but this
    /// is only available in .NET 4.7 or later (unless installing the ValusType package).
    /// <see cref=""/></summary>
    /// <typeparam name="TKey"></typeparam>
    public abstract class EventAggregatorGeneric<TKey>
    {

        protected object Lock { get; } = new object();

        protected virtual Dictionary<TKey, IList<INotificationSubscription>> Subscriptions { get; } = new Dictionary<TKey, IList<INotificationSubscription>>();



        public void PublishNotification<TSender, TEventArgs, TFilterData>(TSender sender, TEventArgs eventArgs, TFilterData filterInfo)
            where TSender : class where TFilterData : class
        {
            throw new NotImplementedException();
        }

        public INotificationSubscription<TSender, TEventArgs, TFilterData> SubscribeToNotifications<TSender, TEventArgs, TFilterData>()
            where TSender : class where TFilterData : class
        {
            throw new NotImplementedException();

        }


        /// <summary>Returns the list of subscriptions contained under the specific key.</summary>
        /// <param name="key">Key to access list of subscriptions of the same type (i.e., subscriptions that have the
        /// same parameter type of the generic <see cref="NotificationFilter{TSender, TEventArgs, TFilterData}"/> delegate).</param>
        /// <returns></returns>
        protected IList<INotificationSubscription> GetSubscriptions(TKey key)
        {
            if (Subscriptions.ContainsKey(key))
            {
                return Subscriptions[key];
            } else
            {
                return null;
            }
        }

        /// <summary>Adds subscription to the list of subscriptions accessible via the specified key. The same 
        /// <paramref name="subscription"/> is added only once.</summary>
        /// <param name="key">The key to be used to access the list of subscriptions registered at this key.</param>
        /// <param name="subscription">Subscription to be added to the list of subscriptions under the specified key.</param>
        protected virtual void AddSubscription(TKey key, INotificationSubscription subscription)
        {
            IList<INotificationSubscription> typeSubscriptionList = GetSubscriptions(key);
            if (typeSubscriptionList == null)
            {
                typeSubscriptionList = new List<INotificationSubscription>();
                Subscriptions[key] = typeSubscriptionList;
            } 
            if (!typeSubscriptionList.Contains(subscription))
            {
                typeSubscriptionList.Add(subscription);
            } 
        }


        protected abstract TKey CreateKey(Type senderType, Type eventArgsType, Type filterType);

        protected TKey CreateKey<TSender, TEventArgs, TFilterData>()
            where TSender : class where TFilterData : class
        {
            return CreateKey(typeof(TSender), typeof(TEventArgs), typeof(TFilterData));
        }

        protected TKey CreateKeyNofiltered<TSender, TEventArgs>()
            where TSender : class 
        {
            return CreateKey<TSender, TEventArgs, object>();
        }

        protected TKey CreateKeyNofiltered<TEventArgs>()
        {
            return CreateKey<object, TEventArgs, object>();
        }

        protected virtual INotificationSubscription<TSender, TEventArgs, TFilterData> CreateSubscription<TSender, TEventArgs, TFilterData>(
                INotificationSubscriber<TSender, TEventArgs> subscriber, 
                INotificationFilter<TSender, TEventArgs, TFilterData> filter)
            where TSender : class where TFilterData : class
        {
            return new NotificationSubscription<TSender, TEventArgs, TFilterData>(subscriber, filter);
        }

        protected virtual INotificationSubscriber<TSender, TEventArgs> CreateSubscriberFromDelegate<TSender, TEventArgs>(
                NotificationHandler<TSender, TEventArgs> notificationHandler)
            where TSender : class 
        {
            return new NotificationSubscriber<TSender, TEventArgs>(notificationHandler);
        }

        protected virtual INotificationFilter<TSender, TEventArgs, TFilterData> CreateFilterFromDelegate<TSender, TEventArgs, TFilterData>(
                NotificationFilterDelegate<TSender, TEventArgs, TFilterData> filterDelegate)
            where TSender : class where TFilterData : class
        {
            return new NotificationFilter<TSender, TEventArgs, TFilterData>(filterDelegate);
        }

    } // EventAggregatorGenericBase<TKey>




    /// <summary>Struct used as key in generic event aggregators instead of <see cref="ValueTuple{Type, Type, Type}"/> when
    /// this type is not available (e.g. in .NET Framework versions earlier than 7.2).
    /// <para>Important properties are that this is a value type, it is immutable, and implements <see cref="IEqualityComparer{EventTypeKey}"/>.</para></summary>
    public class EventTypeKey : IEqualityComparer<EventTypeKey>
    {
        
        private Type Key1_TSender;

        private Type Key2_TEventArgs;

        private Type Key3_TFilterData;

        public EventTypeKey(Type k1, Type k2, Type k3) { Key1_TSender = k1; Key2_TEventArgs = k2; Key3_TFilterData = k3; }


        bool IEqualityComparer<EventTypeKey>.Equals(EventTypeKey k1, EventTypeKey k2)
        {
            if (k1 == null && k2 == null)
                return true;
            else if (k1 == null || k2 == null)
                return false;
            else
                return k1.Key1_TSender.Equals(k2.Key1_TSender) && k1.Key2_TEventArgs.Equals(k2.Key2_TEventArgs) && k1.Key3_TFilterData.Equals(k2.Key3_TFilterData);
        }

        int IEqualityComparer<EventTypeKey>.GetHashCode(EventTypeKey key)
        {
            int hashcode = 17;
            hashcode = unchecked(hashcode * 314159 + (Key1_TSender == null? 3: Key1_TSender.GetHashCode()));
            hashcode = unchecked(hashcode * 314159 + (Key2_TEventArgs == null ? 5 : Key2_TEventArgs.GetHashCode()));
            hashcode = unchecked(hashcode * 314159 + (Key3_TFilterData == null ? 7 : Key3_TFilterData.GetHashCode()));
            return hashcode;
        }

    }


}
