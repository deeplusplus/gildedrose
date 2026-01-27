using System;
using System.Runtime.CompilerServices;

namespace GildedRoseKata;

public interface IMagicBox
{
    public Item GetItem();
    public String GetName();
    public int GetSellInForDay(int days);
    public int GetQuality(int days);
    public string GetStringForDay(int days);
}