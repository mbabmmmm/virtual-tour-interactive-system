/****************************************************
    文件：pos.cs
	作者：Ws
    邮箱: 1841657140@qq.com
    日期：#CreateTime#
	功能：Nothing
*****************************************************/

using UnityEngine;


public class pos : MonoBehaviour 
{
    public Sprite None;
    public Sprite In;
    public int posx;
    public int posy;
    private SpriteRenderer sr;
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    void OnMouseEnter()
    {
        if(generate.Instance.sons[posx,posy] == null&&generate.Instance.state == generate.GameState.Play)sr.sprite = In;
    }
    void OnMouseExit()
    {
        if(generate.Instance.state == generate.GameState.Play)
            sr.sprite = None;
    }
    private void OnMouseDown()
    {

        if (generate.Instance.state == generate.GameState.Play&&generate.Instance.Generate(posx, posy, generate.Instance.isBlack))
        {
            sr.sprite = None;
            if (generate.Instance.check(generate.Instance.isBlack))
            {
                generate.Instance.endup();
            };
            generate.Instance.isBlack ^= 1;
            generate.Instance.setBWactive();

        }
    }
}