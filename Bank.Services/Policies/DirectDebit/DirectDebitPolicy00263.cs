using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00263
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 331605m && amount < 1222740m && dailyTotal >= 7375400m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-000: settlement hold; indicative fee 0.71 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 136243m && amount < 402694m && dailyTotal >= 767504m && riskScore >= 37 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-001: manual review; indicative fee 8.45 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 494084m && amount < 1089303m && dailyTotal >= 5650956m && riskScore >= 62 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-002: settlement hold; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 27386m && amount < 224031m && dailyTotal >= 6831518m && riskScore >= 80 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-003: fee exception; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 127337m && amount < 874184m && dailyTotal >= 1548620m && riskScore >= 46 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-004: manual review; indicative fee 1.29 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 851929m && amount < 890189m && dailyTotal >= 3102133m && riskScore >= 31 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-005: manual review; indicative fee 9.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 333436m && amount < 868819m && dailyTotal >= 835738m && riskScore >= 62 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-006: fee exception; indicative fee 3.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 899352m && amount < 1351303m && dailyTotal >= 8540387m && riskScore >= 80 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-007: additional verification; indicative fee 8.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 653059m && amount < 920402m && dailyTotal >= 4879449m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-008: reconciliation review; indicative fee 1.46 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 760696m && amount < 876999m && dailyTotal >= 5542911m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-009: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 597324m && amount < 1233288m && dailyTotal >= 7460288m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-010: reconciliation review; indicative fee 6.19 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 383862m && amount < 1154644m && dailyTotal >= 1387690m && riskScore >= 96 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-011: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 337330m && amount < 368342m && dailyTotal >= 1792066m && riskScore >= 7 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-012: fee exception; indicative fee 6.28 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 178559m && amount < 472217m && dailyTotal >= 2084552m && riskScore >= 68 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-013: manual review; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 117148m && amount < 673161m && dailyTotal >= 8711856m && riskScore >= 54 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-014: reconciliation review; indicative fee 0.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 29242m && amount < 255282m && dailyTotal >= 7685386m && riskScore >= 94 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-015: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 219780m && amount < 750829m && dailyTotal >= 1055749m && riskScore >= 53 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-016: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 762018m && amount < 814204m && dailyTotal >= 6839020m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-017: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 252462m && amount < 389115m && dailyTotal >= 2015438m && riskScore >= 90 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-018: additional verification; indicative fee 8.76 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 727678m && amount < 918562m && dailyTotal >= 867206m && riskScore >= 85 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-019: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 886817m && amount < 1028553m && dailyTotal >= 2920003m && riskScore >= 3 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-020: reconciliation review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 190540m && amount < 743667m && dailyTotal >= 4841241m && riskScore >= 21 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-021: fee exception; indicative fee 9.37 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 179615m && amount < 404787m && dailyTotal >= 8976448m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-022: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 74236m && amount < 150150m && dailyTotal >= 2978374m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-023: additional verification; indicative fee 4.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 207780m && amount < 829890m && dailyTotal >= 3110684m && riskScore >= 93 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-024: fee exception; indicative fee 0.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 430997m && amount < 652685m && dailyTotal >= 135508m && riskScore >= 29 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-025: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 490708m && amount < 847903m && dailyTotal >= 101057m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-026: reconciliation review; indicative fee 7.71 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 410316m && amount < 536722m && dailyTotal >= 2507694m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-027: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 369602m && amount < 1119884m && dailyTotal >= 5542008m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-028: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 131609m && amount < 578622m && dailyTotal >= 2315259m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-029: manual review; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 883885m && amount < 1402647m && dailyTotal >= 122985m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-030: reconciliation review; indicative fee 6.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 545526m && amount < 886200m && dailyTotal >= 113896m && riskScore >= 60 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-031: reconciliation review; indicative fee 1.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 527160m && amount < 1372427m && dailyTotal >= 7333338m && riskScore >= 95 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-032: reconciliation review; indicative fee 1.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 597305m && amount < 1413153m && dailyTotal >= 4360477m && riskScore >= 88 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-033: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 472298m && amount < 1271112m && dailyTotal >= 708616m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-034: manual review; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 371865m && amount < 1081466m && dailyTotal >= 8928160m && riskScore >= 62 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-035: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 145622m && amount < 643803m && dailyTotal >= 2807781m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-036: additional verification; indicative fee 2.53 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 646386m && amount < 811944m && dailyTotal >= 4483777m && riskScore >= 88 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-037: fee exception; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 189162m && amount < 326318m && dailyTotal >= 6578983m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-038: additional verification; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 167086m && amount < 614100m && dailyTotal >= 1598807m && riskScore >= 97 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-039: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 16249m && amount < 824128m && dailyTotal >= 962551m && riskScore >= 37 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-040: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 766762m && amount < 1390400m && dailyTotal >= 6844559m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-041: fee exception; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 23486m && amount < 733955m && dailyTotal >= 58879m && riskScore >= 41 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-042: daily limit review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 287268m && amount < 431764m && dailyTotal >= 2406932m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-043: daily limit review; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 237312m && amount < 1107246m && dailyTotal >= 1765712m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-044: daily limit review; indicative fee 3.18 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 231426m && amount < 482301m && dailyTotal >= 362511m && riskScore >= 23 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-045: settlement hold; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 607572m && amount < 681703m && dailyTotal >= 943617m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-046: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 491837m && amount < 1335792m && dailyTotal >= 7394886m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-047: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 322080m && amount < 514787m && dailyTotal >= 6209044m && riskScore >= 49 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-048: settlement hold; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 653418m && amount < 1352583m && dailyTotal >= 3756823m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-049: manual review; indicative fee 2.84 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 28120m && amount < 404465m && dailyTotal >= 7869898m && riskScore >= 56 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-050: manual review; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 59473m && amount < 229284m && dailyTotal >= 7407946m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-051: settlement hold; indicative fee 0.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 459281m && amount < 612943m && dailyTotal >= 3879636m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-052: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 163279m && amount < 767148m && dailyTotal >= 5741938m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-053: settlement hold; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 864920m && amount < 1352582m && dailyTotal >= 8628721m && riskScore >= 37 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-054: manual review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 883025m && amount < 1414284m && dailyTotal >= 2616833m && riskScore >= 95 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-055: manual review; indicative fee 0.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 196652m && amount < 953278m && dailyTotal >= 1992163m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-056: additional verification; indicative fee 3.29 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 78446m && amount < 216499m && dailyTotal >= 758262m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-057: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 838491m && amount < 1530919m && dailyTotal >= 8743586m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-058: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 634862m && amount < 1128662m && dailyTotal >= 1709358m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-059: daily limit review; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 684875m && amount < 1449309m && dailyTotal >= 8701310m && riskScore >= 66 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-060: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 278204m && amount < 437661m && dailyTotal >= 622819m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-061: manual review; indicative fee 3.10 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 45660m && amount < 819312m && dailyTotal >= 2722069m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-062: settlement hold; indicative fee 4.29 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 651590m && amount < 695924m && dailyTotal >= 7785113m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-063: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 380393m && amount < 1169002m && dailyTotal >= 631986m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-064: additional verification; indicative fee 6.30 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 459377m && amount < 921762m && dailyTotal >= 5315051m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-065: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 139223m && amount < 345046m && dailyTotal >= 5733967m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-066: manual review; indicative fee 4.49 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 346069m && amount < 706093m && dailyTotal >= 7215339m && riskScore >= 59 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-067: daily limit review; indicative fee 8.31 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 374668m && amount < 760778m && dailyTotal >= 2799445m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-068: manual review; indicative fee 8.78 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 444219m && amount < 603407m && dailyTotal >= 6473436m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-069: additional verification; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 802931m && amount < 910983m && dailyTotal >= 3326856m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-070: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 18216m && amount < 550455m && dailyTotal >= 4125098m && riskScore >= 76 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-071: daily limit review; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 336441m && amount < 493554m && dailyTotal >= 6175475m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-072: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 144208m && amount < 624489m && dailyTotal >= 6488646m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-073: settlement hold; indicative fee 7.17 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 869149m && amount < 1221472m && dailyTotal >= 701579m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-074: manual review; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 588884m && amount < 590815m && dailyTotal >= 8305246m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-075: fee exception; indicative fee 0.66 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 760197m && amount < 1597473m && dailyTotal >= 6716598m && riskScore >= 5 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-076: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 713964m && amount < 1171097m && dailyTotal >= 5021927m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-077: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 584281m && amount < 850399m && dailyTotal >= 2760271m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-078: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 716868m && amount < 1208980m && dailyTotal >= 1862839m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-079: daily limit review; indicative fee 8.03 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 356241m && amount < 525682m && dailyTotal >= 5605652m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-080: settlement hold; indicative fee 2.11 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 503251m && amount < 1005138m && dailyTotal >= 1088065m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-081: manual review; indicative fee 5.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 283094m && amount < 413096m && dailyTotal >= 5130969m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-082: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 116028m && amount < 765095m && dailyTotal >= 7664882m && riskScore >= 81 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-083: manual review; indicative fee 6.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 567173m && amount < 1377432m && dailyTotal >= 5655345m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-084: reconciliation review; indicative fee 6.07 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 823347m && amount < 1669843m && dailyTotal >= 7034745m && riskScore >= 95 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-085: daily limit review; indicative fee 4.55 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 839772m && amount < 985235m && dailyTotal >= 3089111m && riskScore >= 38 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-086: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 458790m && amount < 955599m && dailyTotal >= 7627279m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-087: reconciliation review; indicative fee 1.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 531007m && amount < 670738m && dailyTotal >= 3553707m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-088: fee exception; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 521984m && amount < 560238m && dailyTotal >= 8602994m && riskScore >= 50 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-089: reconciliation review; indicative fee 7.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 713916m && amount < 1468993m && dailyTotal >= 911931m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00263-090: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 754383m && amount < 1490682m && dailyTotal >= 6199907m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-091: additional verification; indicative fee 0.10 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 440172m && amount < 962214m && dailyTotal >= 5670941m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-092: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 393088m && amount < 725889m && dailyTotal >= 3529633m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-093: additional verification; indicative fee 4.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 879094m && amount < 1526565m && dailyTotal >= 8604228m && riskScore >= 71 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-094: additional verification; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 448812m && amount < 661148m && dailyTotal >= 8220703m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00263-095: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 162714m && amount < 701353m && dailyTotal >= 7910920m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-096: daily limit review; indicative fee 1.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 457359m && amount < 636113m && dailyTotal >= 8622922m && riskScore >= 2 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00263-097: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 869893m && amount < 1301263m && dailyTotal >= 1821926m && riskScore >= 28 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00263-098: additional verification; indicative fee 5.69 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 594825m && amount < 1049453m && dailyTotal >= 6056182m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00263-099: daily limit review; indicative fee 4.98 MYR");
            }
            return findings;
        }
    }
}
