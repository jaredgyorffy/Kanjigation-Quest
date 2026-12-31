using Core.Singleton;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class ServiceLocator : StandaloneSingleton<ServiceLocator>
{
    private Dictionary<string, ILocatableService> services;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        services = new Dictionary<string, ILocatableService>();
    }

    public T Get<T>() where T : ILocatableService
    {
        string key = typeof(T).Name;
        if (services.ContainsKey(key) == false)
        {
            bool missingServiceResolved = ResolveMissingService<T>();
            if (missingServiceResolved)
            {
                Debug.LogWarning($"Missing {key} service was registered as a dummy service.");
            }
            else
            {
                Debug.LogError($"Dummy service for {key} was not registered with {GetType().Name}. Ensure a dummy class with the matching interface has the {typeof(DummyServiceAttribute).Name} attribute.");
                throw new InvalidOperationException();
            }
        }
        return (T)services[key];
    }

    private bool ResolveMissingService<T>() where T : ILocatableService
    {
        Type interfaceType = typeof(T);

        var serviceType = Assembly.GetExecutingAssembly().GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract)
            .FirstOrDefault(type =>
            {
                var attr = type.GetCustomAttribute<DummyServiceAttribute>();
                return attr != null && attr.InterfaceType == interfaceType;
            });

        if (serviceType == null)
        {
            return false;
        }

        var instance = Activator.CreateInstance(serviceType);
        Register<T>((T)instance);
        return true;
    }

    public void Register<T>(T service) where T : ILocatableService
    {
        string key = typeof(T).Name;
        if (services.ContainsKey(key))
        {
            Debug.LogError($"Attempted to register service of type {key} which is already registered with the {GetType().Name}.");
            return;
        }

        services.Add(key, service);
    }

    public void Unregister<T>() where T : ILocatableService
    {
        string key = typeof(T).Name;
        if (!services.ContainsKey(key))
        {
            Debug.LogError($"Attempted to unregister service of type {key} which is not registered with the {GetType().Name}.");
            return;
        }

        services.Remove(key);
    }

    public void UnregisterAllServices()
    {
        for (int i = services.Count - 1; i >= 0; i--)
        {
            if (services.ElementAt(i).Value.ShouldUnregisterOnSceneChange)
            {
                services.Remove(services.ElementAt(i).Key);
            }
        }
    }

    public void ForceUnregisterAllServices()
    {
        for (int i = services.Count - 1; i >= 0; i--)
        {
            services.Remove(services.ElementAt(i).Key);
        }
    }
}