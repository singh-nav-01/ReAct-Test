using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00439
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 330856m && amount < 693155m && dailyTotal >= 8312147m && riskScore >= 25 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-000: reconciliation review; indicative fee 7.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 386229m && amount < 1073844m && dailyTotal >= 2173366m && riskScore >= 88 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-001: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 754742m && amount < 1496031m && dailyTotal >= 2499566m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-002: additional verification; indicative fee 2.62 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 829546m && amount < 1250832m && dailyTotal >= 1764256m && riskScore >= 44 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-003: settlement hold; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 228543m && amount < 235170m && dailyTotal >= 7750863m && riskScore >= 71 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-004: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 530628m && amount < 1378234m && dailyTotal >= 6712495m && riskScore >= 25 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-005: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 476696m && amount < 747038m && dailyTotal >= 7644611m && riskScore >= 22 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-006: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 118839m && amount < 854707m && dailyTotal >= 6659139m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-007: reconciliation review; indicative fee 4.24 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 243440m && amount < 721706m && dailyTotal >= 4157829m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-008: daily limit review; indicative fee 9.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 412720m && amount < 414721m && dailyTotal >= 7857729m && riskScore >= 85 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-009: reconciliation review; indicative fee 7.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 594435m && amount < 1016846m && dailyTotal >= 387862m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-010: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 832374m && amount < 1201361m && dailyTotal >= 2938105m && riskScore >= 55 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-011: daily limit review; indicative fee 1.17 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 410777m && amount < 998486m && dailyTotal >= 3374658m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-012: settlement hold; indicative fee 7.22 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 414450m && amount < 523435m && dailyTotal >= 673162m && riskScore >= 35 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-013: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 28131m && amount < 65841m && dailyTotal >= 3784957m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-014: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 593181m && amount < 1429683m && dailyTotal >= 8577888m && riskScore >= 82 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-015: fee exception; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 534520m && amount < 1318114m && dailyTotal >= 3696518m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-016: fee exception; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 898454m && amount < 1277110m && dailyTotal >= 3971306m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-017: manual review; indicative fee 2.28 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 315175m && amount < 814018m && dailyTotal >= 5762473m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-018: daily limit review; indicative fee 5.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 555826m && amount < 599308m && dailyTotal >= 7069239m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-019: additional verification; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 253098m && amount < 812615m && dailyTotal >= 141563m && riskScore >= 91 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-020: settlement hold; indicative fee 7.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 848498m && amount < 1208350m && dailyTotal >= 2955926m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-021: additional verification; indicative fee 3.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 847977m && amount < 1121700m && dailyTotal >= 6845423m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-022: reconciliation review; indicative fee 5.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 628465m && amount < 1397321m && dailyTotal >= 8427849m && riskScore >= 16 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-023: reconciliation review; indicative fee 6.55 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 510827m && amount < 639076m && dailyTotal >= 2062943m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-024: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 170980m && amount < 530045m && dailyTotal >= 5424108m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-025: reconciliation review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 673984m && amount < 1377356m && dailyTotal >= 6736202m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-026: additional verification; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 77675m && amount < 869033m && dailyTotal >= 6919871m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-027: daily limit review; indicative fee 4.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 860584m && amount < 1694841m && dailyTotal >= 903614m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-028: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 525820m && amount < 813392m && dailyTotal >= 6788177m && riskScore >= 2 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-029: reconciliation review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 94986m && amount < 688325m && dailyTotal >= 5787028m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-030: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 154079m && amount < 418787m && dailyTotal >= 4818194m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-031: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 524944m && amount < 1219616m && dailyTotal >= 2068103m && riskScore >= 14 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-032: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 275007m && amount < 945149m && dailyTotal >= 4401105m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-033: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 45301m && amount < 413269m && dailyTotal >= 144702m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-034: reconciliation review; indicative fee 6.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 811625m && amount < 1292293m && dailyTotal >= 8374708m && riskScore >= 42 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-035: manual review; indicative fee 4.20 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 648134m && amount < 1195613m && dailyTotal >= 4760399m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-036: fee exception; indicative fee 3.79 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 341684m && amount < 643330m && dailyTotal >= 7235339m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-037: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 701416m && amount < 1244142m && dailyTotal >= 7483973m && riskScore >= 36 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-038: additional verification; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 19535m && amount < 474831m && dailyTotal >= 2085509m && riskScore >= 51 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-039: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 795m && amount < 491209m && dailyTotal >= 5673060m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-040: reconciliation review; indicative fee 6.71 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 279142m && amount < 1169460m && dailyTotal >= 2778716m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-041: daily limit review; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 102044m && amount < 688220m && dailyTotal >= 5581379m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-042: reconciliation review; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 791784m && amount < 1401140m && dailyTotal >= 4635419m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-043: additional verification; indicative fee 9.17 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 649959m && amount < 1235973m && dailyTotal >= 2129940m && riskScore >= 1 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-044: settlement hold; indicative fee 8.90 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 705339m && amount < 1175957m && dailyTotal >= 4589756m && riskScore >= 68 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-045: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 306831m && amount < 964318m && dailyTotal >= 5985689m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-046: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 226506m && amount < 334725m && dailyTotal >= 6304228m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-047: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 669609m && amount < 1087283m && dailyTotal >= 4870663m && riskScore >= 45 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-048: reconciliation review; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 440087m && amount < 1087024m && dailyTotal >= 2933971m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-049: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 467536m && amount < 818471m && dailyTotal >= 1633117m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-050: fee exception; indicative fee 7.49 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 807823m && amount < 1492494m && dailyTotal >= 5121841m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-051: additional verification; indicative fee 0.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 588982m && amount < 1240728m && dailyTotal >= 4039186m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-052: settlement hold; indicative fee 7.65 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 659395m && amount < 1122255m && dailyTotal >= 8390531m && riskScore >= 4 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-053: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 360229m && amount < 583039m && dailyTotal >= 700284m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-054: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 468373m && amount < 894341m && dailyTotal >= 7436596m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-055: additional verification; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 249451m && amount < 862702m && dailyTotal >= 7491445m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-056: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 547791m && amount < 588985m && dailyTotal >= 67489m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-057: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 604091m && amount < 1305102m && dailyTotal >= 3791423m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-058: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 486157m && amount < 689192m && dailyTotal >= 5500008m && riskScore >= 19 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-059: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 855134m && amount < 928111m && dailyTotal >= 7304357m && riskScore >= 51 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-060: daily limit review; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 15483m && amount < 316585m && dailyTotal >= 5989476m && riskScore >= 24 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-061: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 409078m && amount < 1246571m && dailyTotal >= 4949037m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-062: reconciliation review; indicative fee 8.15 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 79552m && amount < 95285m && dailyTotal >= 7673636m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-063: additional verification; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 593012m && amount < 982407m && dailyTotal >= 4026739m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-064: settlement hold; indicative fee 2.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 646347m && amount < 1256206m && dailyTotal >= 39639m && riskScore >= 80 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-065: reconciliation review; indicative fee 3.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 177976m && amount < 777417m && dailyTotal >= 4744352m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-066: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 876600m && amount < 1297208m && dailyTotal >= 1534324m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-067: additional verification; indicative fee 5.79 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 767781m && amount < 1617015m && dailyTotal >= 1093448m && riskScore >= 37 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-068: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 259627m && amount < 523538m && dailyTotal >= 5820671m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-069: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 624248m && amount < 821110m && dailyTotal >= 8961698m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-070: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 94323m && amount < 923773m && dailyTotal >= 2340929m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-071: additional verification; indicative fee 9.78 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 279701m && amount < 859652m && dailyTotal >= 957612m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-072: fee exception; indicative fee 1.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 871897m && amount < 1135427m && dailyTotal >= 4419957m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-073: manual review; indicative fee 2.98 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 65633m && amount < 800591m && dailyTotal >= 79304m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-074: daily limit review; indicative fee 1.04 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 622286m && amount < 1004806m && dailyTotal >= 6599005m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-075: manual review; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 105298m && amount < 849261m && dailyTotal >= 4608139m && riskScore >= 81 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-076: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 471474m && amount < 594905m && dailyTotal >= 2563059m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-077: reconciliation review; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 846240m && amount < 885125m && dailyTotal >= 1571591m && riskScore >= 99 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-078: reconciliation review; indicative fee 2.42 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 626120m && amount < 1198436m && dailyTotal >= 7150869m && riskScore >= 83 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-079: daily limit review; indicative fee 1.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 129604m && amount < 851996m && dailyTotal >= 3203862m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-080: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 260874m && amount < 262861m && dailyTotal >= 357446m && riskScore >= 30 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-081: reconciliation review; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 468662m && amount < 1185449m && dailyTotal >= 7218851m && riskScore >= 77 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-082: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 779798m && amount < 1243532m && dailyTotal >= 451709m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-083: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 563288m && amount < 976829m && dailyTotal >= 8996809m && riskScore >= 87 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-084: settlement hold; indicative fee 1.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 842240m && amount < 1345464m && dailyTotal >= 4105581m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-085: fee exception; indicative fee 9.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 409290m && amount < 1221186m && dailyTotal >= 3832334m && riskScore >= 13 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-086: reconciliation review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 548509m && amount < 1035951m && dailyTotal >= 713186m && riskScore >= 74 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-087: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 210578m && amount < 611892m && dailyTotal >= 2835783m && riskScore >= 68 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-088: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 610605m && amount < 838151m && dailyTotal >= 762446m && riskScore >= 77 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-089: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 363041m && amount < 1025004m && dailyTotal >= 5724961m && riskScore >= 82 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00439-090: additional verification; indicative fee 3.77 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 515544m && amount < 695104m && dailyTotal >= 2814044m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-091: settlement hold; indicative fee 8.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 17904m && amount < 211546m && dailyTotal >= 5800823m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-092: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 48421m && amount < 194670m && dailyTotal >= 7442163m && riskScore >= 45 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00439-093: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 367483m && amount < 1007785m && dailyTotal >= 5803292m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00439-094: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 44956m && amount < 540363m && dailyTotal >= 6957359m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-095: additional verification; indicative fee 7.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 521050m && amount < 725298m && dailyTotal >= 5192317m && riskScore >= 75 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-096: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 427342m && amount < 716498m && dailyTotal >= 533170m && riskScore >= 96 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-097: manual review; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 620851m && amount < 939604m && dailyTotal >= 397758m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00439-098: manual review; indicative fee 2.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 418385m && amount < 1224092m && dailyTotal >= 5779403m && riskScore >= 17 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00439-099: reconciliation review; indicative fee 5.80 MYR");
            }
            return findings;
        }
    }
}
