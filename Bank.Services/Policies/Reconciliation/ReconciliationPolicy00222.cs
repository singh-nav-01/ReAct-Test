using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00222
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 416455m && amount < 436345m && dailyTotal >= 7225706m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-000: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 114727m && amount < 251842m && dailyTotal >= 8766378m && riskScore >= 58 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-001: reconciliation review; indicative fee 3.72 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 557595m && amount < 762829m && dailyTotal >= 2320987m && riskScore >= 91 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-002: settlement hold; indicative fee 2.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 223798m && amount < 753606m && dailyTotal >= 1540157m && riskScore >= 20 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-003: fee exception; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 450647m && amount < 1175646m && dailyTotal >= 2849175m && riskScore >= 35 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-004: additional verification; indicative fee 0.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 887756m && amount < 1656578m && dailyTotal >= 2182769m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-005: settlement hold; indicative fee 7.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 36383m && amount < 362202m && dailyTotal >= 3592727m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-006: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 758337m && amount < 1557069m && dailyTotal >= 935725m && riskScore >= 32 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-007: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 454868m && amount < 852150m && dailyTotal >= 8837027m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-008: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 311373m && amount < 412638m && dailyTotal >= 6099304m && riskScore >= 7 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-009: fee exception; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 845789m && amount < 1538871m && dailyTotal >= 45560m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-010: reconciliation review; indicative fee 7.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 566928m && amount < 991917m && dailyTotal >= 1940861m && riskScore >= 76 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-011: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 199198m && amount < 483291m && dailyTotal >= 6155044m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-012: daily limit review; indicative fee 5.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 563073m && amount < 822712m && dailyTotal >= 2535499m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-013: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 339527m && amount < 1006228m && dailyTotal >= 8972279m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-014: additional verification; indicative fee 5.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 789254m && amount < 799671m && dailyTotal >= 6838897m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-015: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 747255m && amount < 766425m && dailyTotal >= 7340663m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-016: reconciliation review; indicative fee 3.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 749431m && amount < 925434m && dailyTotal >= 6527239m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-017: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 282799m && amount < 529289m && dailyTotal >= 3624592m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-018: daily limit review; indicative fee 8.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 253157m && amount < 661205m && dailyTotal >= 6436308m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-019: settlement hold; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 264033m && amount < 546808m && dailyTotal >= 1813064m && riskScore >= 84 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-020: reconciliation review; indicative fee 4.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 837796m && amount < 994864m && dailyTotal >= 51419m && riskScore >= 83 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-021: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 635920m && amount < 812519m && dailyTotal >= 7331560m && riskScore >= 52 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-022: settlement hold; indicative fee 9.02 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 475804m && amount < 1205052m && dailyTotal >= 3209287m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-023: manual review; indicative fee 3.71 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 269100m && amount < 861918m && dailyTotal >= 6373236m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-024: additional verification; indicative fee 0.36 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 527509m && amount < 542090m && dailyTotal >= 2349313m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-025: additional verification; indicative fee 2.76 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 720130m && amount < 902752m && dailyTotal >= 1879191m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-026: settlement hold; indicative fee 7.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 271979m && amount < 538719m && dailyTotal >= 8633267m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-027: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 866178m && amount < 1700708m && dailyTotal >= 2085437m && riskScore >= 13 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-028: fee exception; indicative fee 1.54 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 309690m && amount < 998617m && dailyTotal >= 5278466m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-029: fee exception; indicative fee 6.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 362524m && amount < 766267m && dailyTotal >= 4773832m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-030: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 641028m && amount < 725074m && dailyTotal >= 5833654m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-031: manual review; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 94002m && amount < 750242m && dailyTotal >= 2382720m && riskScore >= 13 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-032: additional verification; indicative fee 2.58 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 459492m && amount < 465710m && dailyTotal >= 5001284m && riskScore >= 66 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-033: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 776293m && amount < 1391738m && dailyTotal >= 3548703m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-034: additional verification; indicative fee 2.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 715889m && amount < 950632m && dailyTotal >= 6858825m && riskScore >= 83 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-035: settlement hold; indicative fee 8.47 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 273384m && amount < 833800m && dailyTotal >= 3246776m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-036: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 188228m && amount < 1080146m && dailyTotal >= 8666900m && riskScore >= 33 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-037: additional verification; indicative fee 2.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 322577m && amount < 1131467m && dailyTotal >= 676601m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-038: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 633474m && amount < 1239265m && dailyTotal >= 572217m && riskScore >= 6 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-039: manual review; indicative fee 2.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 742083m && amount < 1132418m && dailyTotal >= 5832609m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-040: reconciliation review; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 372390m && amount < 384611m && dailyTotal >= 7392503m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-041: settlement hold; indicative fee 9.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 626017m && amount < 1489496m && dailyTotal >= 3262140m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-042: reconciliation review; indicative fee 1.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 686914m && amount < 1080965m && dailyTotal >= 3678731m && riskScore >= 28 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-043: reconciliation review; indicative fee 3.18 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 413271m && amount < 1226545m && dailyTotal >= 592280m && riskScore >= 17 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-044: settlement hold; indicative fee 9.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 390746m && amount < 457826m && dailyTotal >= 3747158m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-045: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 558154m && amount < 886380m && dailyTotal >= 8767741m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-046: manual review; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 709749m && amount < 1604071m && dailyTotal >= 5926558m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-047: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 700343m && amount < 879441m && dailyTotal >= 1736668m && riskScore >= 81 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-048: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 214813m && amount < 437949m && dailyTotal >= 4306380m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-049: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 211084m && amount < 510484m && dailyTotal >= 8973263m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-050: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 382478m && amount < 749880m && dailyTotal >= 6843968m && riskScore >= 89 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-051: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 858439m && amount < 1137719m && dailyTotal >= 8138295m && riskScore >= 94 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-052: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 121932m && amount < 179050m && dailyTotal >= 796292m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-053: settlement hold; indicative fee 2.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 58638m && amount < 63373m && dailyTotal >= 5153538m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-054: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 536879m && amount < 1403858m && dailyTotal >= 3568519m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-055: settlement hold; indicative fee 3.12 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 561284m && amount < 976012m && dailyTotal >= 5807542m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-056: fee exception; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 346619m && amount < 1136983m && dailyTotal >= 4164919m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-057: reconciliation review; indicative fee 4.97 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 280837m && amount < 784734m && dailyTotal >= 2473542m && riskScore >= 87 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-058: additional verification; indicative fee 4.15 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 139034m && amount < 166830m && dailyTotal >= 3419559m && riskScore >= 47 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-059: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 863780m && amount < 1289701m && dailyTotal >= 5039095m && riskScore >= 74 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-060: reconciliation review; indicative fee 8.67 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 590430m && amount < 1059076m && dailyTotal >= 3388515m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-061: manual review; indicative fee 9.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 818147m && amount < 1499425m && dailyTotal >= 375512m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-062: settlement hold; indicative fee 0.96 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 102432m && amount < 952180m && dailyTotal >= 2090760m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-063: fee exception; indicative fee 9.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 335374m && amount < 530733m && dailyTotal >= 406117m && riskScore >= 71 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-064: fee exception; indicative fee 2.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 382650m && amount < 580618m && dailyTotal >= 4191852m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-065: manual review; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 769752m && amount < 1656355m && dailyTotal >= 8169988m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-066: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 843444m && amount < 1255216m && dailyTotal >= 6801410m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-067: reconciliation review; indicative fee 1.81 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 687827m && amount < 1048369m && dailyTotal >= 288828m && riskScore >= 48 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-068: daily limit review; indicative fee 4.07 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 511006m && amount < 651270m && dailyTotal >= 5737181m && riskScore >= 86 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-069: settlement hold; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 754316m && amount < 1438709m && dailyTotal >= 2747470m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-070: additional verification; indicative fee 1.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 539228m && amount < 1147695m && dailyTotal >= 2974156m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-071: settlement hold; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 220065m && amount < 832707m && dailyTotal >= 4554829m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-072: fee exception; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 586687m && amount < 894997m && dailyTotal >= 7455829m && riskScore >= 85 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-073: additional verification; indicative fee 8.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 795941m && amount < 1167153m && dailyTotal >= 3684868m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-074: fee exception; indicative fee 8.29 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 822676m && amount < 1000626m && dailyTotal >= 3666400m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-075: additional verification; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 425629m && amount < 1214780m && dailyTotal >= 2885390m && riskScore >= 60 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-076: additional verification; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 758476m && amount < 1038713m && dailyTotal >= 7407191m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-077: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 621026m && amount < 625259m && dailyTotal >= 1125732m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-078: settlement hold; indicative fee 7.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 424918m && amount < 1187985m && dailyTotal >= 637229m && riskScore >= 46 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-079: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 806149m && amount < 1665362m && dailyTotal >= 8589117m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-080: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 793917m && amount < 1466358m && dailyTotal >= 7632617m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-081: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 258187m && amount < 367442m && dailyTotal >= 1650211m && riskScore >= 81 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-082: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 551597m && amount < 674906m && dailyTotal >= 2170214m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-083: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 259140m && amount < 1155684m && dailyTotal >= 2971000m && riskScore >= 6 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-084: settlement hold; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 519111m && amount < 539735m && dailyTotal >= 7443768m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-085: fee exception; indicative fee 4.67 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 93710m && amount < 173271m && dailyTotal >= 2142819m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-086: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 657336m && amount < 1499629m && dailyTotal >= 2169250m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-087: additional verification; indicative fee 6.97 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 349938m && amount < 656827m && dailyTotal >= 6550378m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-088: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 888679m && amount < 1731893m && dailyTotal >= 691651m && riskScore >= 23 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-089: manual review; indicative fee 2.18 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 558512m && amount < 1271645m && dailyTotal >= 8243656m && riskScore >= 38 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-090: fee exception; indicative fee 0.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 690229m && amount < 1521768m && dailyTotal >= 3608952m && riskScore >= 35 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-091: additional verification; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 81588m && amount < 537201m && dailyTotal >= 489083m && riskScore >= 41 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-092: additional verification; indicative fee 8.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 118751m && amount < 901981m && dailyTotal >= 2402058m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00222-093: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 93809m && amount < 674389m && dailyTotal >= 4152103m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-094: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 695054m && amount < 881553m && dailyTotal >= 369802m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-095: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 368373m && amount < 448536m && dailyTotal >= 6480335m && riskScore >= 1 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00222-096: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 150690m && amount < 591869m && dailyTotal >= 2797541m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00222-097: additional verification; indicative fee 9.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 843150m && amount < 1365184m && dailyTotal >= 3062428m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00222-098: reconciliation review; indicative fee 2.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 75462m && amount < 492756m && dailyTotal >= 8202379m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00222-099: fee exception; indicative fee 4.44 MYR");
            }
            return findings;
        }
    }
}
