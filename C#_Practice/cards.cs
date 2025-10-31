/*
using System;

class Card {
    public int rank;
    public int strength;
    public char suit;

    public Card(string s){
        if (s[0] == '1'){
            rank = strength = 10;
    }
        else if (Char.IsLetter(s[0])){
            if (s[0] == 'J')
                rank = strength = 11;
            else if (s[0] == 'Q')
                rank = strength = 12;
            else if (s[0] == 'K')
                rank = strength = 13;
            else    {
                rank = 1;
                strength = 14;
        }
        }
        else
            rank = strength = s[0] - '0';
        suit = s[s.Length - 1];
            

    }

}

class Hand {

    public string[] hands;
    public int score;

    public Hand(string s){
        hands = s.Split(' ');
        score = Score(s);

    }

    public int compare(Hand h){
        if (h.score < score) return 1;
        else if (h.score > score) return -1;
        else return 0;
    }

    public int Score(string s){

        int[] scoreArray = new int[15];
        Array.Fill(scoreArray, 0);

        foreach (string hand in hands){
            Card Rank = new Card(hand);
            scoreArray[Rank.strength]++;
        }
        int maxCards = 0;
        int IndexMax = 0;
        for (int i = 2; i <= 14; ++i){
            if (scoreArray[i] >= maxCards){
                maxCards = scoreArray[i];
                IndexMax = i;
            }
        }
        
        if (maxCards == 1){
            return IndexMax;
        }
        else if (maxCards == 2){
            return 10 * IndexMax * 2;
        }
        else if (maxCards == 3){
            return 100 * IndexMax * 3;
        }
        else {
            return 1000 * IndexMax * 4;
        }


    }
}
*/