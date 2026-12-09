using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00520
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 265945m && amount < 636901m && dailyTotal >= 4807141m && riskScore >= 70 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-000: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 703173m && amount < 1528026m && dailyTotal >= 5262641m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-001: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 277900m && amount < 849780m && dailyTotal >= 3455751m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-002: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 637201m && amount < 1459233m && dailyTotal >= 747306m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-003: settlement hold; indicative fee 6.20 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 521208m && amount < 823198m && dailyTotal >= 6702526m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-004: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 773047m && amount < 1204443m && dailyTotal >= 7938099m && riskScore >= 71 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-005: settlement hold; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 628104m && amount < 766496m && dailyTotal >= 469793m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-006: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 61124m && amount < 960180m && dailyTotal >= 500891m && riskScore >= 18 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-007: fee exception; indicative fee 8.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 165179m && amount < 1028760m && dailyTotal >= 1014155m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-008: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 307100m && amount < 822270m && dailyTotal >= 7768582m && riskScore >= 11 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-009: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 348346m && amount < 723230m && dailyTotal >= 6355780m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-010: fee exception; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 541230m && amount < 755550m && dailyTotal >= 8030153m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-011: additional verification; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 566136m && amount < 927500m && dailyTotal >= 6800620m && riskScore >= 63 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-012: fee exception; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 555885m && amount < 1423780m && dailyTotal >= 235105m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-013: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 603632m && amount < 1317706m && dailyTotal >= 7513914m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-014: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 777416m && amount < 1530166m && dailyTotal >= 708168m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-015: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 874449m && amount < 979501m && dailyTotal >= 6411462m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-016: manual review; indicative fee 7.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 604308m && amount < 1064598m && dailyTotal >= 6561380m && riskScore >= 6 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-017: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 754198m && amount < 1055884m && dailyTotal >= 933060m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-018: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 773795m && amount < 992271m && dailyTotal >= 5951948m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-019: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 183382m && amount < 643060m && dailyTotal >= 4518750m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-020: fee exception; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 554737m && amount < 945928m && dailyTotal >= 4149236m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-021: reconciliation review; indicative fee 1.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 197662m && amount < 662590m && dailyTotal >= 759356m && riskScore >= 76 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-022: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 98912m && amount < 865539m && dailyTotal >= 3773181m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-023: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 257005m && amount < 806595m && dailyTotal >= 5435526m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-024: daily limit review; indicative fee 9.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 577129m && amount < 944775m && dailyTotal >= 3780899m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-025: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 620148m && amount < 1021755m && dailyTotal >= 3538051m && riskScore >= 55 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-026: manual review; indicative fee 8.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 10488m && amount < 834524m && dailyTotal >= 6724163m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-027: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 520764m && amount < 1103287m && dailyTotal >= 5020164m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-028: settlement hold; indicative fee 9.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 202790m && amount < 1090229m && dailyTotal >= 4794031m && riskScore >= 46 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-029: additional verification; indicative fee 9.87 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 327192m && amount < 1014248m && dailyTotal >= 7804576m && riskScore >= 25 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-030: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 350828m && amount < 824314m && dailyTotal >= 3026391m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-031: fee exception; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 194369m && amount < 370693m && dailyTotal >= 176736m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-032: manual review; indicative fee 1.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 508203m && amount < 1120326m && dailyTotal >= 8682550m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-033: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 693272m && amount < 695715m && dailyTotal >= 3094541m && riskScore >= 49 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-034: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 173559m && amount < 517995m && dailyTotal >= 1483043m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-035: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 16524m && amount < 388847m && dailyTotal >= 7870019m && riskScore >= 94 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-036: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 701560m && amount < 1425376m && dailyTotal >= 6155603m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-037: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 84969m && amount < 473809m && dailyTotal >= 8579212m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-038: fee exception; indicative fee 7.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 524308m && amount < 1280593m && dailyTotal >= 6323830m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-039: reconciliation review; indicative fee 6.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 866797m && amount < 877821m && dailyTotal >= 8493608m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-040: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 115720m && amount < 445553m && dailyTotal >= 8150931m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-041: fee exception; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 553101m && amount < 1215736m && dailyTotal >= 6667450m && riskScore >= 87 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-042: reconciliation review; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 284729m && amount < 884117m && dailyTotal >= 43204m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-043: additional verification; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 16285m && amount < 490391m && dailyTotal >= 33458m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-044: fee exception; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 7493m && amount < 879529m && dailyTotal >= 78489m && riskScore >= 2 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-045: daily limit review; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 96886m && amount < 645969m && dailyTotal >= 8773938m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-046: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 1238m && amount < 863856m && dailyTotal >= 6154687m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-047: manual review; indicative fee 7.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 620423m && amount < 845172m && dailyTotal >= 7554001m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-048: settlement hold; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 518690m && amount < 644022m && dailyTotal >= 5886924m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-049: fee exception; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 11703m && amount < 534562m && dailyTotal >= 7758140m && riskScore >= 58 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-050: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 802507m && amount < 869732m && dailyTotal >= 6799360m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-051: additional verification; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 151369m && amount < 1041824m && dailyTotal >= 2834672m && riskScore >= 32 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-052: daily limit review; indicative fee 3.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 823851m && amount < 1050538m && dailyTotal >= 282977m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-053: settlement hold; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 754257m && amount < 1599319m && dailyTotal >= 7698634m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-054: manual review; indicative fee 5.64 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 236699m && amount < 1102745m && dailyTotal >= 7448934m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-055: daily limit review; indicative fee 2.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 861857m && amount < 1520327m && dailyTotal >= 8345709m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-056: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 466341m && amount < 935375m && dailyTotal >= 8386898m && riskScore >= 63 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-057: fee exception; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 844630m && amount < 1416427m && dailyTotal >= 1619771m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-058: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 277868m && amount < 583970m && dailyTotal >= 5621129m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-059: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 536855m && amount < 917789m && dailyTotal >= 7302447m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-060: daily limit review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 541579m && amount < 1118354m && dailyTotal >= 2906596m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-061: additional verification; indicative fee 1.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 546291m && amount < 835423m && dailyTotal >= 1404352m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-062: settlement hold; indicative fee 4.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 61854m && amount < 492318m && dailyTotal >= 8037996m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-063: manual review; indicative fee 4.03 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 397148m && amount < 715478m && dailyTotal >= 940994m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-064: daily limit review; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 113506m && amount < 852102m && dailyTotal >= 1594721m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-065: manual review; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 374747m && amount < 1126233m && dailyTotal >= 7800395m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-066: additional verification; indicative fee 2.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 59018m && amount < 67943m && dailyTotal >= 1138013m && riskScore >= 22 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-067: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 749138m && amount < 1164103m && dailyTotal >= 8505045m && riskScore >= 71 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-068: daily limit review; indicative fee 5.33 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 845665m && amount < 1520025m && dailyTotal >= 3397624m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-069: manual review; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 259951m && amount < 423626m && dailyTotal >= 5945757m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-070: reconciliation review; indicative fee 6.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 157217m && amount < 495934m && dailyTotal >= 7436670m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-071: settlement hold; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 592199m && amount < 770766m && dailyTotal >= 5661413m && riskScore >= 36 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-072: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 503344m && amount < 818494m && dailyTotal >= 7470549m && riskScore >= 19 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-073: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 493937m && amount < 545398m && dailyTotal >= 2295676m && riskScore >= 48 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-074: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 311543m && amount < 943991m && dailyTotal >= 2274547m && riskScore >= 82 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-075: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 364343m && amount < 1060932m && dailyTotal >= 8714323m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-076: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 304900m && amount < 770320m && dailyTotal >= 748498m && riskScore >= 51 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-077: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 641901m && amount < 1077346m && dailyTotal >= 3094864m && riskScore >= 96 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-078: manual review; indicative fee 3.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 405888m && amount < 1124966m && dailyTotal >= 1458137m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-079: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 817953m && amount < 1492135m && dailyTotal >= 108842m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-080: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 314374m && amount < 315688m && dailyTotal >= 3915245m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-081: daily limit review; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 605793m && amount < 958105m && dailyTotal >= 8359252m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-082: daily limit review; indicative fee 4.57 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 767295m && amount < 1556712m && dailyTotal >= 3495249m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-083: additional verification; indicative fee 9.33 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 343439m && amount < 697876m && dailyTotal >= 6118467m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-084: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 860789m && amount < 1727451m && dailyTotal >= 3780635m && riskScore >= 97 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-085: settlement hold; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 7493m && amount < 12376m && dailyTotal >= 3229062m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-086: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 575164m && amount < 798634m && dailyTotal >= 1912011m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-087: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 820624m && amount < 1125759m && dailyTotal >= 3669881m && riskScore >= 13 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-088: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 643364m && amount < 693153m && dailyTotal >= 708363m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-089: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 627428m && amount < 879519m && dailyTotal >= 7373526m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-090: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 430218m && amount < 1000266m && dailyTotal >= 6033697m && riskScore >= 18 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-091: daily limit review; indicative fee 1.94 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 770737m && amount < 1332957m && dailyTotal >= 8515072m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-092: fee exception; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 399412m && amount < 459763m && dailyTotal >= 435447m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-093: daily limit review; indicative fee 1.82 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 35088m && amount < 761000m && dailyTotal >= 1587126m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00520-094: additional verification; indicative fee 0.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 577437m && amount < 661410m && dailyTotal >= 3169539m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00520-095: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 70584m && amount < 538363m && dailyTotal >= 442755m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-096: reconciliation review; indicative fee 5.46 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 198073m && amount < 1086171m && dailyTotal >= 5637953m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00520-097: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 861091m && amount < 924497m && dailyTotal >= 6088183m && riskScore >= 7 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00520-098: fee exception; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 501737m && amount < 556605m && dailyTotal >= 2183657m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00520-099: manual review; indicative fee 0.02 MYR");
            }
            return findings;
        }
    }
}
