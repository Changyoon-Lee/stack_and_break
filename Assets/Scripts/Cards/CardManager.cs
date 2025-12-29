using System.Collections.Generic;
using UnityEngine;
using StackAndBreak.Data;

namespace StackAndBreak.Cards
{
    public class CardManager : MonoBehaviour
    {
        public static CardManager Instance { get; private set; }

        [Header("Card Settings")]
        [SerializeField] private List<CardData> availableCards = new List<CardData>();
        [SerializeField] private List<CardData> playerDeck = new List<CardData>();

        private CardResolver cardResolver;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

            cardResolver = GetComponent<CardResolver>();
            if (cardResolver == null)
            {
                cardResolver = gameObject.AddComponent<CardResolver>();
            }
        }

        public void AddCardToDeck(CardData card)
        {
            if (card != null && !playerDeck.Contains(card))
            {
                playerDeck.Add(card);
            }
        }

        public void RemoveCardFromDeck(CardData card)
        {
            playerDeck.Remove(card);
        }

        public void UseCard(CardData card)
        {
            if (card != null && cardResolver != null)
            {
                cardResolver.ResolveCard(card);
            }
        }

        public List<CardData> GetPlayerDeck()
        {
            return new List<CardData>(playerDeck);
        }

        public List<CardData> GetAvailableCards()
        {
            return new List<CardData>(availableCards);
        }
    }
}

