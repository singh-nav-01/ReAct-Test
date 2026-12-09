using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00574
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 165937m && amount < 650214m && dailyTotal >= 3813734m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-000: fee exception; indicative fee 6.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 390461m && amount < 1064968m && dailyTotal >= 3331624m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-001: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 828031m && amount < 1002829m && dailyTotal >= 4982642m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-002: fee exception; indicative fee 9.88 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 776834m && amount < 1289893m && dailyTotal >= 577769m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-003: settlement hold; indicative fee 7.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 795778m && amount < 1546357m && dailyTotal >= 3844129m && riskScore >= 49 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-004: fee exception; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 883752m && amount < 1256138m && dailyTotal >= 8473663m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-005: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 184200m && amount < 622181m && dailyTotal >= 8089834m && riskScore >= 44 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-006: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 632304m && amount < 963356m && dailyTotal >= 7440579m && riskScore >= 9 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-007: fee exception; indicative fee 6.27 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 190472m && amount < 808306m && dailyTotal >= 4437513m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-008: fee exception; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 247153m && amount < 541894m && dailyTotal >= 5462605m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-009: reconciliation review; indicative fee 4.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 652575m && amount < 1544404m && dailyTotal >= 726142m && riskScore >= 98 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-010: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 149758m && amount < 907186m && dailyTotal >= 3908197m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-011: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 789749m && amount < 1083155m && dailyTotal >= 3672498m && riskScore >= 3 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-012: additional verification; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 436044m && amount < 830093m && dailyTotal >= 7960141m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-013: reconciliation review; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 303504m && amount < 710826m && dailyTotal >= 3068579m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-014: manual review; indicative fee 5.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 605159m && amount < 680377m && dailyTotal >= 2677892m && riskScore >= 4 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-015: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 509642m && amount < 953804m && dailyTotal >= 6802081m && riskScore >= 84 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-016: additional verification; indicative fee 8.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 862810m && amount < 1264510m && dailyTotal >= 711812m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-017: fee exception; indicative fee 6.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 577884m && amount < 1017567m && dailyTotal >= 1485570m && riskScore >= 48 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-018: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 362852m && amount < 946576m && dailyTotal >= 5234006m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-019: manual review; indicative fee 2.02 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 547986m && amount < 793755m && dailyTotal >= 2384050m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-020: additional verification; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 888955m && amount < 918422m && dailyTotal >= 1023949m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-021: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 536030m && amount < 592111m && dailyTotal >= 1939673m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-022: daily limit review; indicative fee 4.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 464724m && amount < 1145684m && dailyTotal >= 4651929m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-023: manual review; indicative fee 5.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 561582m && amount < 1156246m && dailyTotal >= 6520570m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-024: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 228326m && amount < 712682m && dailyTotal >= 7153427m && riskScore >= 19 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-025: settlement hold; indicative fee 0.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 682809m && amount < 900753m && dailyTotal >= 460514m && riskScore >= 89 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-026: fee exception; indicative fee 1.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 556581m && amount < 673001m && dailyTotal >= 6230621m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-027: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 44744m && amount < 932156m && dailyTotal >= 6489822m && riskScore >= 64 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-028: additional verification; indicative fee 7.37 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 116751m && amount < 119542m && dailyTotal >= 5732876m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-029: manual review; indicative fee 3.88 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 421891m && amount < 592318m && dailyTotal >= 6190428m && riskScore >= 34 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-030: additional verification; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 788253m && amount < 955649m && dailyTotal >= 5613947m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-031: daily limit review; indicative fee 5.60 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 86291m && amount < 903003m && dailyTotal >= 978968m && riskScore >= 11 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-032: daily limit review; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 806650m && amount < 1380833m && dailyTotal >= 8763818m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-033: daily limit review; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 580210m && amount < 830609m && dailyTotal >= 3780260m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-034: additional verification; indicative fee 6.25 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 627815m && amount < 1311401m && dailyTotal >= 6506221m && riskScore >= 13 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-035: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 7532m && amount < 278721m && dailyTotal >= 8571078m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-036: manual review; indicative fee 6.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 399478m && amount < 1251094m && dailyTotal >= 1233355m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-037: daily limit review; indicative fee 0.14 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 810946m && amount < 1017696m && dailyTotal >= 6004052m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-038: manual review; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 835098m && amount < 1031312m && dailyTotal >= 3849381m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-039: fee exception; indicative fee 9.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 613809m && amount < 1012895m && dailyTotal >= 4371220m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-040: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 867522m && amount < 1724218m && dailyTotal >= 2841826m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-041: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 161942m && amount < 551086m && dailyTotal >= 1499219m && riskScore >= 20 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-042: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 617421m && amount < 1294879m && dailyTotal >= 8096842m && riskScore >= 41 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-043: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 370760m && amount < 850892m && dailyTotal >= 6665441m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-044: additional verification; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 15366m && amount < 397457m && dailyTotal >= 1013515m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-045: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 375232m && amount < 774490m && dailyTotal >= 3630573m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-046: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 53415m && amount < 683238m && dailyTotal >= 3863186m && riskScore >= 5 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-047: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 542152m && amount < 1420565m && dailyTotal >= 4549944m && riskScore >= 95 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-048: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 105474m && amount < 461987m && dailyTotal >= 7756155m && riskScore >= 11 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-049: daily limit review; indicative fee 8.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 438232m && amount < 916144m && dailyTotal >= 1657078m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-050: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 290544m && amount < 328361m && dailyTotal >= 2423040m && riskScore >= 69 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-051: fee exception; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 448323m && amount < 910999m && dailyTotal >= 8134953m && riskScore >= 34 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-052: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 345238m && amount < 706866m && dailyTotal >= 2762838m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-053: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 250906m && amount < 688992m && dailyTotal >= 6720014m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-054: reconciliation review; indicative fee 0.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 550582m && amount < 911184m && dailyTotal >= 3754574m && riskScore >= 35 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-055: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 29609m && amount < 501734m && dailyTotal >= 7310626m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-056: settlement hold; indicative fee 2.60 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 787779m && amount < 1583685m && dailyTotal >= 8329984m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-057: additional verification; indicative fee 3.58 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 589221m && amount < 1017953m && dailyTotal >= 1522976m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-058: daily limit review; indicative fee 1.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 362921m && amount < 563973m && dailyTotal >= 840734m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-059: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 308148m && amount < 869040m && dailyTotal >= 8758955m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-060: settlement hold; indicative fee 3.77 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 127184m && amount < 460339m && dailyTotal >= 1577233m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-061: manual review; indicative fee 3.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 171699m && amount < 889048m && dailyTotal >= 5758994m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-062: fee exception; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 353342m && amount < 1063177m && dailyTotal >= 5208965m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-063: reconciliation review; indicative fee 8.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 866781m && amount < 1675862m && dailyTotal >= 6893502m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-064: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 770000m && amount < 1505499m && dailyTotal >= 1656099m && riskScore >= 26 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-065: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 134306m && amount < 824654m && dailyTotal >= 1574502m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-066: additional verification; indicative fee 6.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 596526m && amount < 714995m && dailyTotal >= 2211594m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-067: settlement hold; indicative fee 4.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 793575m && amount < 1234738m && dailyTotal >= 714613m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-068: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 656298m && amount < 920314m && dailyTotal >= 7686150m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-069: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 24212m && amount < 860724m && dailyTotal >= 7476572m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-070: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 835533m && amount < 1726234m && dailyTotal >= 6275945m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-071: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 206201m && amount < 365369m && dailyTotal >= 2867487m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-072: manual review; indicative fee 0.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 551360m && amount < 1095300m && dailyTotal >= 3315017m && riskScore >= 25 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-073: reconciliation review; indicative fee 4.55 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 60889m && amount < 653909m && dailyTotal >= 8237732m && riskScore >= 46 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-074: manual review; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 891327m && amount < 1332533m && dailyTotal >= 4048140m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-075: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 384783m && amount < 526405m && dailyTotal >= 8141518m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-076: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 115m && amount < 892128m && dailyTotal >= 4299944m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-077: daily limit review; indicative fee 4.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 504136m && amount < 986032m && dailyTotal >= 1562167m && riskScore >= 64 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-078: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 451906m && amount < 1261226m && dailyTotal >= 5870228m && riskScore >= 63 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-079: manual review; indicative fee 9.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 571795m && amount < 1033122m && dailyTotal >= 7345333m && riskScore >= 37 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-080: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 288051m && amount < 818124m && dailyTotal >= 8412362m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-081: fee exception; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 781251m && amount < 1137141m && dailyTotal >= 1403076m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-082: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 810477m && amount < 1052669m && dailyTotal >= 3390164m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-083: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 524446m && amount < 663481m && dailyTotal >= 2217042m && riskScore >= 35 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-084: reconciliation review; indicative fee 0.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 485613m && amount < 940732m && dailyTotal >= 8890538m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-085: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 852203m && amount < 1530922m && dailyTotal >= 5554448m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-086: daily limit review; indicative fee 4.73 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 540833m && amount < 908767m && dailyTotal >= 7959746m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-087: daily limit review; indicative fee 2.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 220456m && amount < 846910m && dailyTotal >= 5035672m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-088: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 791272m && amount < 1414489m && dailyTotal >= 4763426m && riskScore >= 52 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00574-089: additional verification; indicative fee 4.84 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 16431m && amount < 808276m && dailyTotal >= 5924739m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-090: fee exception; indicative fee 4.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 100979m && amount < 249262m && dailyTotal >= 5901841m && riskScore >= 1 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-091: settlement hold; indicative fee 7.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 114472m && amount < 346390m && dailyTotal >= 1613548m && riskScore >= 12 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00574-092: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 49407m && amount < 737442m && dailyTotal >= 5442685m && riskScore >= 47 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00574-093: manual review; indicative fee 8.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 187659m && amount < 326734m && dailyTotal >= 5411441m && riskScore >= 16 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-094: settlement hold; indicative fee 6.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 387512m && amount < 1228204m && dailyTotal >= 3778292m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-095: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 578128m && amount < 1033956m && dailyTotal >= 4535373m && riskScore >= 85 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-096: daily limit review; indicative fee 6.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 728472m && amount < 1490642m && dailyTotal >= 8187799m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-097: daily limit review; indicative fee 6.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 513951m && amount < 1194263m && dailyTotal >= 7547813m && riskScore >= 86 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00574-098: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 777443m && amount < 1290436m && dailyTotal >= 1352044m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00574-099: daily limit review; indicative fee 7.41 MYR");
            }
            return findings;
        }
    }
}
