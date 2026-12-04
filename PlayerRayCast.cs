using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRayCast : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private float _raycastDistance = 1f;
    [SerializeField] private GameObject _interactPromtUI;
    [SerializeField] private GameObject _chestUI; 


    private void Start()
    {
        _camera = GetComponentInChildren<Camera>();

    }
    void Update()
    {
        RaycastHit hit;
        Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);

        if(Physics.Raycast(ray, out hit, _raycastDistance, _layerMask))
        {
            if (hit.transform.CompareTag("Chest"))
            {
                if (_interactPromtUI != null)
                    _interactPromtUI.SetActive(true);

                if (Input.GetKeyDown(KeyCode.E))
                {
                    bool isOpen = !_chestUI.activeSelf;
                    _chestUI.SetActive(isOpen);

                    if (isOpen)
                    {
                        ChestInventory inventory = _chestUI.GetComponent<ChestInventory>();

                        if(inventory != null)
                        {
                            inventory.ItemGeneration();
                        }
                        
                    }
                }

            }
        }

        else
        {
            if (_interactPromtUI != null && _interactPromtUI.activeSelf)
                _interactPromtUI.SetActive(false);
        }
    }
}
