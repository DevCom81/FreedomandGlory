using System.Collections.Generic;
using UnityEngine;
using BattleShip;
using Fight;
using System.Linq;

namespace Fight
{
    public delegate void CallFunction(TaskComponent taskComponent);

    public class EnemyCrewsManager : SystemManager
    {
        [field: SerializeField] public CrewComponent[] EnemyCrews { get; private set; }
        private Dictionary<GameObject, CrewComponent> _enemyCrews = new();

        public override void Initialize(SystemGameManager gameManager)
        {
            base.Initialize(gameManager);

            // Initialise les crews ennemis de la même manière que les crews du joueur
            for (int i = 0; i < gameManager.GameState.BoatEnnemy.Seconds.Length && i < EnemyCrews.Length; i++)
            {
                CrewComponent crew = EnemyCrews[i];
                Second second = GameState.BoatEnnemy.Seconds[i];
                GetManager<TriggersManager>().Register(crew.Collider);
                crew.Initialize(second);
                _enemyCrews.Add(crew.gameObject, crew);
            }

            // Enregistre les triggers pour les crews ennemis
            foreach (var trigger in gameManager.GetManager<TriggersManager>().TriggersCollision)
            {
                trigger.BodyEntered += body => OnTriggerEvent(trigger, body, task => task.OnInterractTask());
                trigger.BodyExited += body => OnTriggerEvent(trigger, body, task => task.OnAbortInterractTask());
            }
        }

        public void OnTriggerEvent(TriggerCollision trigger, GameObject body, CallFunction callFunction)
        {
            if (_enemyCrews.TryGetValue(body, out var crew))
            {
                TaskComponent taskAssigned = crew.TaskAssigned;
                if (taskAssigned)
                {
                    // Même logique de détection de trigger que CrewsManager
                    bool isCorrectTrigger = false;
                    
                    if (taskAssigned.Trigger != null)
                    {
                        isCorrectTrigger = taskAssigned.Trigger == trigger;
                    }
                    else
                    {
                        TaskComponent taskFromTrigger = trigger.transform.GetComponentInParent<TaskComponent>();
                        isCorrectTrigger = taskFromTrigger == taskAssigned;
                        
                        if (!isCorrectTrigger)
                        {
                            Transform current = trigger.transform;
                            Transform taskTransform = taskAssigned.transform;
                            
                            while (current != null)
                            {
                                if (current == taskTransform)
                                {
                                    isCorrectTrigger = true;
                                    break;
                                }
                                
                                TaskComponent taskOnCurrent = current.GetComponent<TaskComponent>();
                                if (taskOnCurrent == taskAssigned)
                                {
                                    isCorrectTrigger = true;
                                    break;
                                }
                                
                                current = current.parent;
                            }
                        }
                        
                        if (!isCorrectTrigger && (taskAssigned.name.Contains("Pump") || taskAssigned.name.Contains("pump")))
                        {
                            Transform triggerTransform = trigger.transform;
                            Transform taskTransform = taskAssigned.transform;
                            
                            if (triggerTransform.IsChildOf(taskTransform))
                            {
                                isCorrectTrigger = true;
                            }
                            else
                            {
                                TriggerCollision[] triggersInTask = taskTransform.GetComponentsInChildren<TriggerCollision>();
                                foreach (var triggerInTask in triggersInTask)
                                {
                                    if (triggerInTask == trigger)
                                    {
                                        isCorrectTrigger = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    
                    if (isCorrectTrigger)
                    {
                        callFunction(taskAssigned);
                    }
                }
            }
        }

        public CrewComponent[] GetAvailableCrews()
        {
            return EnemyCrews.Where(crew => crew != null && crew.TaskAssigned == null).ToArray();
        }

        public CrewComponent[] GetAllCrews()
        {
            return EnemyCrews.Where(crew => crew != null).ToArray();
        }
    }
}


