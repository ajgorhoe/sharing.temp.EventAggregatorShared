// Copyright (c) Igor Grešovnik (2008 - present); Investigative Generic Library's experimentation project.

using System;
using System.Collections.Generic;
using System.Text;

namespace IG.Lib.Events
{
    
    /// <summary>Marker interface, to be able to store notification objects of tpye <see cref="INotificationSubscription{TSender, TEventArgs, TFilterData}"/>
    /// with differnt type parameters in the same collection.</summary>
    public interface INotificationSubscription
    {  }

    public interface INotificationSubscription<TSender, TEventArgs, TFilterData>: INotificationSubscription
        where TSender: class
        where TFilterData: class
    {

        INotificationSubscriber<TSender, TEventArgs> Subscriber { get; }

        INotificationFilter<TSender, TEventArgs, TFilterData> Filter { get; }

    }


}
