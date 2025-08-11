using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public partial class MyMono : MonoBehaviour
{
    ///////// Rigidbody  ////////
    
    private Rigidbody __rigidbody;
    private bool __rigidbodyLoaded;

    public Rigidbody _rigidbody {   
        get
        {
            if (!__rigidbodyLoaded)
            {
                __rigidbodyLoaded = true;
                __rigidbody = GetComponentInChildren(typeof(Rigidbody), true) as Rigidbody;
            }
            
            return __rigidbody;
        }
    }
    
    ///////// NavMeshAgent  ////////
    
    private NavMeshAgent __navMeshAgent;
    private bool __navMeshAgentLoaded;

    public NavMeshAgent _navMeshAgent {   
        get
        {
            if (!__navMeshAgentLoaded)
            {
                __navMeshAgentLoaded = true;
                __navMeshAgent = GetComponentInChildren(typeof(NavMeshAgent), true) as NavMeshAgent;
            }
            
            return __navMeshAgent;
        }
    }
    
    ///////// RectTransform  ////////
    
    private RectTransform __rectTransform;
    private bool __rectTransformLoaded;

    public RectTransform _rectTransform {   
        get
        {
            if (!__rectTransformLoaded)
            {
                __rectTransformLoaded = true;
                __rectTransform = GetComponentInChildren(typeof(RectTransform), true) as RectTransform;
            }
            
            return __rectTransform;
        }
    }
    
    ///////// Rigidbody  ////////
    
    private Renderer __renderer;
    private bool __rendererLoaded;

    public Renderer _renderer {   
        get
        {
            if (!__rendererLoaded)
            {
                __rendererLoaded = true;
                __renderer = GetComponentInChildren(typeof(Renderer), true) as Renderer;
            }
            
            return __renderer;
        }
    }
}
