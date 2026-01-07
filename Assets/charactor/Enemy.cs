using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHP = 3;
    public int currentHP;
    // Start is called before the first frame update
    void Start()
    {
       currentHP = maxHP; 
    }

    public void TakeDamage(int damage){
        currentHP -= damage;
        Debug.Log("Enemy HP:" + currentHP);

        if(currentHP <= 0){
            Die();
        }
    }
    void Die(){
        Debug.Log("Enemy Dead");
        Destroy(gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
