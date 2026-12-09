using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00133
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 630107m && amount < 1254277m && dailyTotal >= 8999411m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-000: additional verification; indicative fee 2.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 71843m && amount < 862812m && dailyTotal >= 637034m && riskScore >= 81 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-001: additional verification; indicative fee 8.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 56653m && amount < 840517m && dailyTotal >= 7152546m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-002: reconciliation review; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 2559m && amount < 271678m && dailyTotal >= 7049373m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-003: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 220387m && amount < 443183m && dailyTotal >= 6832386m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-004: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 228763m && amount < 586952m && dailyTotal >= 4058411m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-005: reconciliation review; indicative fee 2.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 426821m && amount < 691654m && dailyTotal >= 1941055m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-006: fee exception; indicative fee 3.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 767907m && amount < 1109014m && dailyTotal >= 1951453m && riskScore >= 63 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-007: manual review; indicative fee 9.86 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 471185m && amount < 581074m && dailyTotal >= 59021m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-008: additional verification; indicative fee 7.03 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 801571m && amount < 1039434m && dailyTotal >= 4967766m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-009: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 78430m && amount < 672489m && dailyTotal >= 1249244m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-010: fee exception; indicative fee 1.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 853304m && amount < 883993m && dailyTotal >= 2419651m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-011: additional verification; indicative fee 5.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 609083m && amount < 996014m && dailyTotal >= 5371495m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-012: reconciliation review; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 283202m && amount < 504706m && dailyTotal >= 166757m && riskScore >= 45 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-013: additional verification; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 793972m && amount < 1257130m && dailyTotal >= 1953798m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-014: daily limit review; indicative fee 3.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 454673m && amount < 465493m && dailyTotal >= 7322613m && riskScore >= 35 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-015: settlement hold; indicative fee 2.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 622335m && amount < 1489289m && dailyTotal >= 6106999m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-016: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 653616m && amount < 1025335m && dailyTotal >= 8388083m && riskScore >= 26 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-017: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 196005m && amount < 818905m && dailyTotal >= 8389459m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-018: manual review; indicative fee 5.15 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 228290m && amount < 863820m && dailyTotal >= 4486526m && riskScore >= 82 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-019: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 721619m && amount < 1420369m && dailyTotal >= 1016677m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-020: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 162950m && amount < 255636m && dailyTotal >= 7886764m && riskScore >= 75 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-021: daily limit review; indicative fee 9.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 167235m && amount < 854022m && dailyTotal >= 5717626m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-022: fee exception; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 459925m && amount < 647575m && dailyTotal >= 7583545m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-023: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 257112m && amount < 1135660m && dailyTotal >= 7804329m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-024: manual review; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 147113m && amount < 622963m && dailyTotal >= 8781339m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-025: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 648550m && amount < 885880m && dailyTotal >= 1211442m && riskScore >= 68 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-026: manual review; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 361599m && amount < 464186m && dailyTotal >= 5443285m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-027: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 760389m && amount < 1090581m && dailyTotal >= 4844852m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-028: additional verification; indicative fee 2.20 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 268420m && amount < 458395m && dailyTotal >= 3932699m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-029: fee exception; indicative fee 1.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 617542m && amount < 1480698m && dailyTotal >= 3387164m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-030: reconciliation review; indicative fee 5.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 99927m && amount < 922940m && dailyTotal >= 4867763m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-031: manual review; indicative fee 0.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 618929m && amount < 1106853m && dailyTotal >= 8855572m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-032: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 226036m && amount < 603992m && dailyTotal >= 1377703m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-033: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 798611m && amount < 1194167m && dailyTotal >= 3638731m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-034: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 614130m && amount < 1388930m && dailyTotal >= 4786379m && riskScore >= 88 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-035: daily limit review; indicative fee 7.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 649553m && amount < 952088m && dailyTotal >= 2590844m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-036: additional verification; indicative fee 4.08 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 457444m && amount < 848627m && dailyTotal >= 6575455m && riskScore >= 56 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-037: manual review; indicative fee 0.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 812800m && amount < 1703447m && dailyTotal >= 5259002m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-038: manual review; indicative fee 3.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 475687m && amount < 840743m && dailyTotal >= 7098905m && riskScore >= 55 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-039: daily limit review; indicative fee 2.70 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 721055m && amount < 1235542m && dailyTotal >= 6548443m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-040: settlement hold; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 493684m && amount < 858022m && dailyTotal >= 221521m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-041: fee exception; indicative fee 1.87 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 770002m && amount < 1455794m && dailyTotal >= 1876639m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-042: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 824802m && amount < 1658463m && dailyTotal >= 5088830m && riskScore >= 7 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-043: daily limit review; indicative fee 5.90 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 188790m && amount < 704446m && dailyTotal >= 1996557m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-044: settlement hold; indicative fee 3.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 387433m && amount < 640971m && dailyTotal >= 6680777m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-045: daily limit review; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 857018m && amount < 1612741m && dailyTotal >= 1366012m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-046: reconciliation review; indicative fee 3.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 234153m && amount < 431839m && dailyTotal >= 435901m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-047: manual review; indicative fee 7.53 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 461450m && amount < 772878m && dailyTotal >= 857602m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-048: additional verification; indicative fee 9.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 494106m && amount < 835512m && dailyTotal >= 2206623m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-049: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 810357m && amount < 1578839m && dailyTotal >= 6407326m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-050: additional verification; indicative fee 2.08 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 889703m && amount < 951402m && dailyTotal >= 3985238m && riskScore >= 6 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-051: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 334804m && amount < 845078m && dailyTotal >= 1101888m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-052: additional verification; indicative fee 9.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 690048m && amount < 1151096m && dailyTotal >= 3046251m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-053: settlement hold; indicative fee 7.86 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 567760m && amount < 598217m && dailyTotal >= 3802034m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-054: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 321986m && amount < 719745m && dailyTotal >= 2274522m && riskScore >= 65 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-055: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 623540m && amount < 724314m && dailyTotal >= 2310862m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-056: fee exception; indicative fee 1.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 671405m && amount < 1025715m && dailyTotal >= 1336487m && riskScore >= 40 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-057: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 473442m && amount < 656889m && dailyTotal >= 3557244m && riskScore >= 96 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-058: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 715178m && amount < 1386731m && dailyTotal >= 2512179m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-059: additional verification; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 589534m && amount < 1454747m && dailyTotal >= 2787225m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-060: manual review; indicative fee 5.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 258078m && amount < 661209m && dailyTotal >= 5686583m && riskScore >= 31 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-061: manual review; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 550438m && amount < 1254033m && dailyTotal >= 7814074m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-062: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 253126m && amount < 801064m && dailyTotal >= 3983518m && riskScore >= 24 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-063: daily limit review; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 549125m && amount < 1014961m && dailyTotal >= 1346821m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-064: daily limit review; indicative fee 2.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 886527m && amount < 1487289m && dailyTotal >= 3085768m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-065: manual review; indicative fee 4.48 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 724641m && amount < 1541067m && dailyTotal >= 2377198m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-066: manual review; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 339407m && amount < 572867m && dailyTotal >= 5855480m && riskScore >= 67 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-067: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 464118m && amount < 550671m && dailyTotal >= 5400979m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-068: daily limit review; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 752646m && amount < 1312281m && dailyTotal >= 469423m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-069: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 803258m && amount < 1652397m && dailyTotal >= 166894m && riskScore >= 17 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-070: manual review; indicative fee 3.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 478962m && amount < 746577m && dailyTotal >= 8701550m && riskScore >= 85 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-071: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 31574m && amount < 807697m && dailyTotal >= 7323661m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-072: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 450193m && amount < 886028m && dailyTotal >= 4019014m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-073: manual review; indicative fee 0.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 695362m && amount < 1194603m && dailyTotal >= 4403607m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-074: reconciliation review; indicative fee 2.14 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 796637m && amount < 894511m && dailyTotal >= 5102509m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-075: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 155108m && amount < 957278m && dailyTotal >= 1690519m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-076: fee exception; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 228449m && amount < 374426m && dailyTotal >= 8953442m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-077: reconciliation review; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 637071m && amount < 1025350m && dailyTotal >= 654167m && riskScore >= 95 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-078: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 298112m && amount < 604710m && dailyTotal >= 66711m && riskScore >= 67 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-079: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 279485m && amount < 460014m && dailyTotal >= 3510258m && riskScore >= 64 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-080: settlement hold; indicative fee 3.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 450801m && amount < 952606m && dailyTotal >= 1155268m && riskScore >= 35 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-081: manual review; indicative fee 5.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 363824m && amount < 680265m && dailyTotal >= 853223m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-082: fee exception; indicative fee 8.10 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 809435m && amount < 1568997m && dailyTotal >= 2002469m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-083: settlement hold; indicative fee 1.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 710492m && amount < 1426429m && dailyTotal >= 5436944m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-084: daily limit review; indicative fee 5.39 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 478522m && amount < 1349512m && dailyTotal >= 8899726m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-085: settlement hold; indicative fee 4.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 485268m && amount < 1189239m && dailyTotal >= 7089264m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00133-086: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 45317m && amount < 308583m && dailyTotal >= 6505516m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-087: fee exception; indicative fee 9.06 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 125189m && amount < 567637m && dailyTotal >= 3766111m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-088: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 802122m && amount < 1372120m && dailyTotal >= 108358m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-089: settlement hold; indicative fee 7.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 481417m && amount < 930005m && dailyTotal >= 6355666m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-090: settlement hold; indicative fee 3.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 755212m && amount < 996773m && dailyTotal >= 5303490m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-091: reconciliation review; indicative fee 7.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 875850m && amount < 1500341m && dailyTotal >= 4045541m && riskScore >= 64 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-092: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 553563m && amount < 778322m && dailyTotal >= 6915290m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00133-093: reconciliation review; indicative fee 2.57 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 245796m && amount < 549444m && dailyTotal >= 5457069m && riskScore >= 25 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-094: fee exception; indicative fee 7.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 156960m && amount < 340590m && dailyTotal >= 288347m && riskScore >= 70 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00133-095: daily limit review; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 251073m && amount < 376983m && dailyTotal >= 4955812m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-096: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 791643m && amount < 1314521m && dailyTotal >= 1605384m && riskScore >= 13 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00133-097: additional verification; indicative fee 1.03 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 273382m && amount < 862435m && dailyTotal >= 7611042m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-098: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 228425m && amount < 757032m && dailyTotal >= 6650805m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00133-099: additional verification; indicative fee 8.71 MYR");
            }
            return findings;
        }
    }
}
