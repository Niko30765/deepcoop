using System;
using System.Collections.Generic;
using System.Linq;

using ModestTree;

using Attributes;
using UnityEngine;

namespace Player.Movement.StateMachine.States
{
    public static class PlayerStateFactory
    {
        public static List<PlayerState> CreateAllStates(PlayerStateMachine stateMachine, Player player)
        {
            // ! The best way to do this is to check only one assembly, but I'm lazy
            // TODO: Change this to only check the assembly where PlayerState is defined
            var baseType = typeof(PlayerState);
            var stateTypes = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t => baseType.IsAssignableFrom(t) && t.HasAttribute<RegisterState>() && !t.IsAbstract)
                .ToList();

            var states = new List<PlayerState>();

            foreach(var type in stateTypes)
            {
                try
                {
                    var state = (PlayerState)Activator.CreateInstance(type, stateMachine, player);
                    states.Add(state);
                }
                catch(Exception e)
                {
                    Debug.LogError($"Error creating state of type {type.Name}: {e.Message}");
                }
            }

            return states;
        }
    }
}