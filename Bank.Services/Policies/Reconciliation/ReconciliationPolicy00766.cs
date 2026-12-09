using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00766
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 36886m && amount < 274671m && dailyTotal >= 4721804m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-000: fee exception; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 712940m && amount < 1000931m && dailyTotal >= 4946465m && riskScore >= 14 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-001: manual review; indicative fee 9.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 438989m && amount < 493980m && dailyTotal >= 619966m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-002: settlement hold; indicative fee 5.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 874254m && amount < 1698898m && dailyTotal >= 4610105m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-003: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 296082m && amount < 924493m && dailyTotal >= 7928971m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-004: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 37576m && amount < 674021m && dailyTotal >= 6104171m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-005: daily limit review; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 563390m && amount < 784273m && dailyTotal >= 730048m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-006: settlement hold; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 26997m && amount < 464387m && dailyTotal >= 3499322m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-007: reconciliation review; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 521429m && amount < 1401479m && dailyTotal >= 7697712m && riskScore >= 24 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-008: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 592545m && amount < 626205m && dailyTotal >= 6685705m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-009: settlement hold; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 743891m && amount < 970198m && dailyTotal >= 3718378m && riskScore >= 19 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-010: fee exception; indicative fee 8.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 447269m && amount < 1234484m && dailyTotal >= 3239836m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-011: additional verification; indicative fee 6.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 783841m && amount < 1213223m && dailyTotal >= 477739m && riskScore >= 55 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-012: settlement hold; indicative fee 0.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 248747m && amount < 936215m && dailyTotal >= 6434166m && riskScore >= 23 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-013: daily limit review; indicative fee 7.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 569239m && amount < 1255781m && dailyTotal >= 2399944m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-014: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 94352m && amount < 119143m && dailyTotal >= 6781888m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-015: manual review; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 472064m && amount < 607897m && dailyTotal >= 5072129m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-016: additional verification; indicative fee 3.75 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 876318m && amount < 1722235m && dailyTotal >= 2198938m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-017: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 483212m && amount < 974855m && dailyTotal >= 3288834m && riskScore >= 45 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-018: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 272881m && amount < 397579m && dailyTotal >= 1537306m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-019: additional verification; indicative fee 6.00 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 658877m && amount < 1372881m && dailyTotal >= 4840005m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-020: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 466475m && amount < 1343610m && dailyTotal >= 5382780m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-021: fee exception; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 874428m && amount < 1295289m && dailyTotal >= 7782239m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-022: manual review; indicative fee 2.14 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 169907m && amount < 360825m && dailyTotal >= 4784771m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-023: daily limit review; indicative fee 1.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 35956m && amount < 922850m && dailyTotal >= 8817020m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-024: reconciliation review; indicative fee 2.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 695283m && amount < 754961m && dailyTotal >= 7657615m && riskScore >= 9 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-025: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 874400m && amount < 1288950m && dailyTotal >= 2016254m && riskScore >= 25 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-026: settlement hold; indicative fee 7.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 683288m && amount < 1463237m && dailyTotal >= 8379101m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-027: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 408168m && amount < 420123m && dailyTotal >= 8173500m && riskScore >= 51 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-028: additional verification; indicative fee 5.26 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 523473m && amount < 1145878m && dailyTotal >= 2269209m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-029: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 840438m && amount < 1609949m && dailyTotal >= 5150105m && riskScore >= 66 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-030: fee exception; indicative fee 5.59 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 180926m && amount < 984188m && dailyTotal >= 6883890m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-031: daily limit review; indicative fee 5.94 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 42988m && amount < 829779m && dailyTotal >= 2929848m && riskScore >= 84 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-032: manual review; indicative fee 9.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 285215m && amount < 625465m && dailyTotal >= 8749405m && riskScore >= 6 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-033: manual review; indicative fee 3.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 518402m && amount < 754181m && dailyTotal >= 4227087m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-034: manual review; indicative fee 4.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 12593m && amount < 209481m && dailyTotal >= 7507308m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-035: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 86976m && amount < 396637m && dailyTotal >= 6592086m && riskScore >= 94 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-036: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 600311m && amount < 1058144m && dailyTotal >= 6162088m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-037: manual review; indicative fee 4.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 307963m && amount < 1078628m && dailyTotal >= 14645m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-038: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 684598m && amount < 1481947m && dailyTotal >= 6745016m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-039: daily limit review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 272155m && amount < 319007m && dailyTotal >= 4236652m && riskScore >= 5 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-040: reconciliation review; indicative fee 0.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 808121m && amount < 1560424m && dailyTotal >= 5578563m && riskScore >= 62 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-041: additional verification; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 150043m && amount < 809411m && dailyTotal >= 2974186m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-042: manual review; indicative fee 2.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 244771m && amount < 548177m && dailyTotal >= 4680294m && riskScore >= 77 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-043: daily limit review; indicative fee 1.54 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 701512m && amount < 904999m && dailyTotal >= 4740231m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-044: fee exception; indicative fee 4.02 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 508808m && amount < 1178236m && dailyTotal >= 136114m && riskScore >= 15 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-045: additional verification; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 456577m && amount < 915135m && dailyTotal >= 4270424m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-046: additional verification; indicative fee 6.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 846094m && amount < 1633391m && dailyTotal >= 217340m && riskScore >= 38 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-047: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 257390m && amount < 340489m && dailyTotal >= 120866m && riskScore >= 83 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-048: daily limit review; indicative fee 9.04 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 368757m && amount < 488167m && dailyTotal >= 2455885m && riskScore >= 61 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-049: daily limit review; indicative fee 3.78 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 272467m && amount < 554803m && dailyTotal >= 4191445m && riskScore >= 40 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-050: manual review; indicative fee 6.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 2543m && amount < 424687m && dailyTotal >= 1461057m && riskScore >= 20 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-051: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 292654m && amount < 402750m && dailyTotal >= 3644615m && riskScore >= 51 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-052: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 711683m && amount < 1482557m && dailyTotal >= 7122919m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-053: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 268567m && amount < 1074348m && dailyTotal >= 4875752m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-054: manual review; indicative fee 4.73 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 270137m && amount < 754260m && dailyTotal >= 850541m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-055: manual review; indicative fee 5.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 9144m && amount < 664285m && dailyTotal >= 2722698m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-056: fee exception; indicative fee 8.44 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 797486m && amount < 1072674m && dailyTotal >= 6974830m && riskScore >= 86 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-057: manual review; indicative fee 4.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 27794m && amount < 280432m && dailyTotal >= 5312181m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-058: additional verification; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 66140m && amount < 210213m && dailyTotal >= 6242656m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-059: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 876864m && amount < 1467436m && dailyTotal >= 3252334m && riskScore >= 93 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-060: daily limit review; indicative fee 8.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 386038m && amount < 1073171m && dailyTotal >= 5957659m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-061: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 13944m && amount < 508435m && dailyTotal >= 7150912m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-062: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 709699m && amount < 1583085m && dailyTotal >= 1024509m && riskScore >= 97 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-063: fee exception; indicative fee 3.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 689631m && amount < 924097m && dailyTotal >= 6856678m && riskScore >= 34 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-064: reconciliation review; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 471256m && amount < 729432m && dailyTotal >= 3869906m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-065: reconciliation review; indicative fee 5.51 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 39352m && amount < 704532m && dailyTotal >= 1856322m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-066: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 64002m && amount < 117370m && dailyTotal >= 2292203m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-067: settlement hold; indicative fee 4.37 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 306198m && amount < 943933m && dailyTotal >= 1308352m && riskScore >= 76 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-068: daily limit review; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 519491m && amount < 854332m && dailyTotal >= 1962269m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-069: settlement hold; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 166275m && amount < 900496m && dailyTotal >= 4810037m && riskScore >= 55 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-070: additional verification; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 153514m && amount < 263140m && dailyTotal >= 8992035m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-071: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 495908m && amount < 782399m && dailyTotal >= 7133967m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-072: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 233267m && amount < 508237m && dailyTotal >= 6849058m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-073: manual review; indicative fee 1.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 317041m && amount < 1063515m && dailyTotal >= 6351326m && riskScore >= 69 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-074: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 264379m && amount < 901702m && dailyTotal >= 593489m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-075: manual review; indicative fee 8.05 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 572470m && amount < 575607m && dailyTotal >= 7136962m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-076: manual review; indicative fee 9.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 521664m && amount < 726971m && dailyTotal >= 1759700m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-077: additional verification; indicative fee 0.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 353963m && amount < 981090m && dailyTotal >= 6040456m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-078: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 445180m && amount < 517726m && dailyTotal >= 5122482m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-079: fee exception; indicative fee 5.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 569530m && amount < 922882m && dailyTotal >= 6380469m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-080: daily limit review; indicative fee 9.53 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 534095m && amount < 1018411m && dailyTotal >= 8953787m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-081: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 118728m && amount < 324983m && dailyTotal >= 3755346m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00766-082: reconciliation review; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 113141m && amount < 471462m && dailyTotal >= 6139598m && riskScore >= 47 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-083: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 29914m && amount < 370726m && dailyTotal >= 1953438m && riskScore >= 46 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-084: reconciliation review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 216318m && amount < 1067865m && dailyTotal >= 1350414m && riskScore >= 67 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-085: fee exception; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 552295m && amount < 582067m && dailyTotal >= 6224615m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-086: settlement hold; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 21310m && amount < 822275m && dailyTotal >= 4193105m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-087: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 182826m && amount < 903376m && dailyTotal >= 1708121m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-088: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 525620m && amount < 547782m && dailyTotal >= 8139429m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-089: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 754874m && amount < 1108931m && dailyTotal >= 1342191m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-090: manual review; indicative fee 7.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 264032m && amount < 918583m && dailyTotal >= 6321691m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-091: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 125216m && amount < 586221m && dailyTotal >= 2414680m && riskScore >= 6 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-092: fee exception; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 122541m && amount < 407883m && dailyTotal >= 2835005m && riskScore >= 60 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-093: daily limit review; indicative fee 8.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 319919m && amount < 400771m && dailyTotal >= 2406561m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-094: additional verification; indicative fee 8.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 62649m && amount < 237233m && dailyTotal >= 7467745m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-095: fee exception; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 579329m && amount < 1353851m && dailyTotal >= 5167622m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00766-096: manual review; indicative fee 1.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 720617m && amount < 1016880m && dailyTotal >= 2794382m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00766-097: reconciliation review; indicative fee 0.82 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 97606m && amount < 447825m && dailyTotal >= 1410936m && riskScore >= 8 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00766-098: additional verification; indicative fee 3.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 295138m && amount < 1148430m && dailyTotal >= 8238966m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00766-099: reconciliation review; indicative fee 5.19 MYR");
            }
            return findings;
        }
    }
}
