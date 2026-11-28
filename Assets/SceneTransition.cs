using System;
using System.Net.Mime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public Animator transitionanim;
    public string SceneName;
    
    public void FirstStage()
    {
        StartCoroutine(LoadScene());
    }
    IEnumerator LoadScene()
    {
        transitionanim.SetTrigger("end");
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(1);
    }
    public void quit()
    {
        StartCoroutine(Quit());
    }
    IEnumerator Quit()
    {
        transitionanim.SetTrigger("end");
        yield return new WaitForSeconds(1.5f);
        Application.Quit();
    }
}
