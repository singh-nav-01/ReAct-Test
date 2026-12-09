using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00696
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 715580m && amount < 795336m && dailyTotal >= 2390081m && riskScore >= 24 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-000: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 757107m && amount < 1056591m && dailyTotal >= 4364111m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-001: settlement hold; indicative fee 4.91 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 549694m && amount < 940149m && dailyTotal >= 1733295m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-002: settlement hold; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 34364m && amount < 230376m && dailyTotal >= 4292104m && riskScore >= 41 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-003: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 519934m && amount < 861738m && dailyTotal >= 4868311m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-004: settlement hold; indicative fee 3.52 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 122547m && amount < 508051m && dailyTotal >= 596115m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-005: manual review; indicative fee 3.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 843994m && amount < 1702539m && dailyTotal >= 7008840m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-006: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 409698m && amount < 776692m && dailyTotal >= 8968289m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-007: settlement hold; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 498445m && amount < 957613m && dailyTotal >= 3037163m && riskScore >= 67 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-008: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 93093m && amount < 553680m && dailyTotal >= 6527449m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-009: reconciliation review; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 798317m && amount < 927750m && dailyTotal >= 3286190m && riskScore >= 49 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-010: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 855906m && amount < 1702626m && dailyTotal >= 482127m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-011: additional verification; indicative fee 8.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 575674m && amount < 679920m && dailyTotal >= 2958249m && riskScore >= 9 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-012: additional verification; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 103881m && amount < 994026m && dailyTotal >= 8584236m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-013: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 513386m && amount < 1107002m && dailyTotal >= 7468033m && riskScore >= 27 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-014: additional verification; indicative fee 0.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 824852m && amount < 1156496m && dailyTotal >= 5137760m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-015: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 186592m && amount < 566196m && dailyTotal >= 5246052m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-016: fee exception; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 220427m && amount < 1112780m && dailyTotal >= 577636m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-017: fee exception; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 664665m && amount < 1324139m && dailyTotal >= 7229470m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-018: reconciliation review; indicative fee 8.11 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 750127m && amount < 993828m && dailyTotal >= 161369m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-019: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 870710m && amount < 1475540m && dailyTotal >= 185988m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-020: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 790045m && amount < 984558m && dailyTotal >= 1006975m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-021: additional verification; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 519807m && amount < 1303012m && dailyTotal >= 8687988m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-022: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 810058m && amount < 909200m && dailyTotal >= 2552262m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-023: manual review; indicative fee 3.40 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 834521m && amount < 1101789m && dailyTotal >= 2394395m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-024: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 657061m && amount < 842543m && dailyTotal >= 6605275m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-025: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 709800m && amount < 1500277m && dailyTotal >= 8650513m && riskScore >= 88 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-026: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 140583m && amount < 446202m && dailyTotal >= 8028604m && riskScore >= 47 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-027: additional verification; indicative fee 0.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 308690m && amount < 1158152m && dailyTotal >= 7954646m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-028: daily limit review; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 78019m && amount < 908660m && dailyTotal >= 3977362m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-029: settlement hold; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 379932m && amount < 431904m && dailyTotal >= 1455280m && riskScore >= 58 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-030: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 3018m && amount < 828253m && dailyTotal >= 6705333m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-031: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 879863m && amount < 1365843m && dailyTotal >= 5465071m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-032: daily limit review; indicative fee 6.49 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 63487m && amount < 410712m && dailyTotal >= 1169505m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-033: manual review; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 517102m && amount < 1102342m && dailyTotal >= 7005587m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-034: reconciliation review; indicative fee 9.93 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 99235m && amount < 241095m && dailyTotal >= 1019797m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-035: settlement hold; indicative fee 0.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 821289m && amount < 1508525m && dailyTotal >= 5721993m && riskScore >= 9 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-036: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 647536m && amount < 955945m && dailyTotal >= 2930501m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-037: manual review; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 100069m && amount < 509146m && dailyTotal >= 1607018m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-038: additional verification; indicative fee 3.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 588811m && amount < 1029224m && dailyTotal >= 5864470m && riskScore >= 4 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-039: additional verification; indicative fee 7.72 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 588183m && amount < 1016806m && dailyTotal >= 5545150m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-040: additional verification; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 515626m && amount < 1373266m && dailyTotal >= 4168843m && riskScore >= 50 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-041: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 688538m && amount < 1194414m && dailyTotal >= 663251m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-042: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 310280m && amount < 1004122m && dailyTotal >= 738255m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-043: additional verification; indicative fee 6.14 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 73152m && amount < 665600m && dailyTotal >= 685765m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-044: fee exception; indicative fee 2.46 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 579812m && amount < 1318523m && dailyTotal >= 1792153m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-045: fee exception; indicative fee 8.18 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 163777m && amount < 820051m && dailyTotal >= 3727907m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-046: daily limit review; indicative fee 8.15 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 696114m && amount < 1045578m && dailyTotal >= 4623662m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-047: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 140086m && amount < 334774m && dailyTotal >= 5543231m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-048: settlement hold; indicative fee 2.58 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 637768m && amount < 1274139m && dailyTotal >= 647719m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-049: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 157180m && amount < 763566m && dailyTotal >= 6776628m && riskScore >= 22 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-050: fee exception; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 652328m && amount < 797310m && dailyTotal >= 4629658m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-051: reconciliation review; indicative fee 6.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 490859m && amount < 892298m && dailyTotal >= 8104570m && riskScore >= 98 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-052: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 132238m && amount < 869905m && dailyTotal >= 3928907m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-053: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 616640m && amount < 780450m && dailyTotal >= 7314352m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-054: manual review; indicative fee 6.92 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 786399m && amount < 1441250m && dailyTotal >= 1879371m && riskScore >= 94 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-055: manual review; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 334177m && amount < 471654m && dailyTotal >= 4263851m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-056: daily limit review; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 292144m && amount < 608143m && dailyTotal >= 171328m && riskScore >= 51 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-057: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 205070m && amount < 268712m && dailyTotal >= 6587903m && riskScore >= 70 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-058: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 358826m && amount < 960807m && dailyTotal >= 2061721m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-059: reconciliation review; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 161257m && amount < 763388m && dailyTotal >= 6488070m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-060: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 610109m && amount < 833742m && dailyTotal >= 7748441m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-061: reconciliation review; indicative fee 9.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 142987m && amount < 723674m && dailyTotal >= 3102606m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-062: reconciliation review; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 867793m && amount < 1601747m && dailyTotal >= 5326580m && riskScore >= 38 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-063: settlement hold; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 351086m && amount < 381290m && dailyTotal >= 3942123m && riskScore >= 65 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-064: additional verification; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 740391m && amount < 1253989m && dailyTotal >= 3564557m && riskScore >= 80 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-065: additional verification; indicative fee 3.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 825302m && amount < 833765m && dailyTotal >= 5826707m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-066: reconciliation review; indicative fee 2.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 346700m && amount < 720012m && dailyTotal >= 4611697m && riskScore >= 84 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-067: settlement hold; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 753570m && amount < 849525m && dailyTotal >= 2733980m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-068: settlement hold; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 779964m && amount < 1142947m && dailyTotal >= 1558190m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-069: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 196232m && amount < 508927m && dailyTotal >= 1668107m && riskScore >= 5 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-070: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 323741m && amount < 1069101m && dailyTotal >= 2059302m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-071: additional verification; indicative fee 1.97 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 774442m && amount < 1071085m && dailyTotal >= 8532483m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-072: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 414609m && amount < 1046437m && dailyTotal >= 8737311m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-073: manual review; indicative fee 5.12 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 666722m && amount < 1094018m && dailyTotal >= 4373478m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00696-074: daily limit review; indicative fee 6.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 850568m && amount < 1627132m && dailyTotal >= 8378023m && riskScore >= 60 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-075: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 189675m && amount < 537097m && dailyTotal >= 4204378m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-076: additional verification; indicative fee 5.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 794754m && amount < 1394484m && dailyTotal >= 3055002m && riskScore >= 12 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-077: manual review; indicative fee 9.63 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 317008m && amount < 1163814m && dailyTotal >= 3167797m && riskScore >= 4 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-078: manual review; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 397811m && amount < 529010m && dailyTotal >= 658160m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-079: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 533383m && amount < 1254694m && dailyTotal >= 1363528m && riskScore >= 64 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-080: additional verification; indicative fee 5.64 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 615486m && amount < 1400062m && dailyTotal >= 8452937m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-081: manual review; indicative fee 4.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 510268m && amount < 1039195m && dailyTotal >= 3319936m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-082: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 157873m && amount < 386935m && dailyTotal >= 1569145m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-083: settlement hold; indicative fee 5.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 837360m && amount < 1214631m && dailyTotal >= 8026538m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-084: settlement hold; indicative fee 7.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 103449m && amount < 677338m && dailyTotal >= 8669956m && riskScore >= 75 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-085: settlement hold; indicative fee 9.92 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 343566m && amount < 782412m && dailyTotal >= 7908704m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-086: additional verification; indicative fee 8.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 24451m && amount < 314000m && dailyTotal >= 3269483m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-087: reconciliation review; indicative fee 3.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 867089m && amount < 962013m && dailyTotal >= 7006457m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-088: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 571665m && amount < 1393007m && dailyTotal >= 250711m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-089: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 316027m && amount < 408716m && dailyTotal >= 7554820m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-090: additional verification; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 776039m && amount < 1566542m && dailyTotal >= 5192139m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-091: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 487979m && amount < 616267m && dailyTotal >= 6186187m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-092: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 580004m && amount < 1167048m && dailyTotal >= 7043204m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-093: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 132361m && amount < 159619m && dailyTotal >= 2162560m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00696-094: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 90795m && amount < 345488m && dailyTotal >= 1003115m && riskScore >= 37 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00696-095: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 835987m && amount < 1325213m && dailyTotal >= 6140416m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-096: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 763299m && amount < 1433394m && dailyTotal >= 3133158m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-097: fee exception; indicative fee 3.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 470920m && amount < 1117939m && dailyTotal >= 8402464m && riskScore >= 37 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00696-098: fee exception; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 193473m && amount < 1037700m && dailyTotal >= 260506m && riskScore >= 72 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00696-099: fee exception; indicative fee 5.99 MYR");
            }
            return findings;
        }
    }
}
