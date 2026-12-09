using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00621
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 809328m && amount < 1226417m && dailyTotal >= 1127627m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-000: additional verification; indicative fee 3.64 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 547612m && amount < 762045m && dailyTotal >= 6372568m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-001: daily limit review; indicative fee 0.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 733654m && amount < 739651m && dailyTotal >= 772495m && riskScore >= 11 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-002: settlement hold; indicative fee 4.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 219649m && amount < 234519m && dailyTotal >= 325090m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-003: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 311451m && amount < 337653m && dailyTotal >= 4256304m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-004: fee exception; indicative fee 0.51 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 170694m && amount < 592055m && dailyTotal >= 2491380m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-005: settlement hold; indicative fee 3.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 735294m && amount < 1632760m && dailyTotal >= 8256892m && riskScore >= 96 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-006: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 888785m && amount < 908105m && dailyTotal >= 1523261m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-007: reconciliation review; indicative fee 6.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 396709m && amount < 683692m && dailyTotal >= 226901m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-008: manual review; indicative fee 0.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 529786m && amount < 1300704m && dailyTotal >= 2302744m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-009: reconciliation review; indicative fee 2.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 562678m && amount < 918931m && dailyTotal >= 294263m && riskScore >= 6 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-010: fee exception; indicative fee 9.13 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 676872m && amount < 1517999m && dailyTotal >= 8968205m && riskScore >= 41 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-011: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 465291m && amount < 760553m && dailyTotal >= 8315972m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-012: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 88887m && amount < 590150m && dailyTotal >= 7309134m && riskScore >= 77 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-013: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 410325m && amount < 1263032m && dailyTotal >= 6628675m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-014: reconciliation review; indicative fee 5.98 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 620650m && amount < 1030890m && dailyTotal >= 8037558m && riskScore >= 7 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-015: additional verification; indicative fee 9.04 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 569084m && amount < 612634m && dailyTotal >= 271568m && riskScore >= 28 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-016: additional verification; indicative fee 1.43 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 783523m && amount < 1180851m && dailyTotal >= 4754978m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-017: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 61224m && amount < 418601m && dailyTotal >= 5043388m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-018: reconciliation review; indicative fee 8.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 578087m && amount < 1226767m && dailyTotal >= 932751m && riskScore >= 20 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-019: manual review; indicative fee 6.64 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 325899m && amount < 848431m && dailyTotal >= 5855037m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-020: settlement hold; indicative fee 4.99 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 516124m && amount < 883756m && dailyTotal >= 3199119m && riskScore >= 15 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-021: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 684649m && amount < 756946m && dailyTotal >= 2361579m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-022: reconciliation review; indicative fee 3.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 26089m && amount < 133433m && dailyTotal >= 1928705m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-023: additional verification; indicative fee 9.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 885010m && amount < 1636793m && dailyTotal >= 8432100m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-024: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 168418m && amount < 603836m && dailyTotal >= 2465698m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-025: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 19870m && amount < 132329m && dailyTotal >= 1612160m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-026: fee exception; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 729586m && amount < 870976m && dailyTotal >= 3254788m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-027: additional verification; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 37220m && amount < 209204m && dailyTotal >= 2462814m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-028: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 797764m && amount < 843401m && dailyTotal >= 6449111m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-029: fee exception; indicative fee 1.23 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 65962m && amount < 953227m && dailyTotal >= 3091234m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-030: settlement hold; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 519237m && amount < 1231366m && dailyTotal >= 8750890m && riskScore >= 19 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-031: fee exception; indicative fee 9.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 685250m && amount < 712392m && dailyTotal >= 8842667m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-032: reconciliation review; indicative fee 8.75 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 517470m && amount < 943320m && dailyTotal >= 5471367m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-033: daily limit review; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 773386m && amount < 1597545m && dailyTotal >= 2788167m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-034: daily limit review; indicative fee 1.29 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 498563m && amount < 809400m && dailyTotal >= 3453872m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-035: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 327404m && amount < 424233m && dailyTotal >= 1312145m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-036: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 9647m && amount < 309083m && dailyTotal >= 5355162m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-037: additional verification; indicative fee 2.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 175545m && amount < 594028m && dailyTotal >= 4398398m && riskScore >= 16 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-038: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 569684m && amount < 788571m && dailyTotal >= 5029490m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-039: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 435357m && amount < 1240220m && dailyTotal >= 1176403m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-040: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 271703m && amount < 559572m && dailyTotal >= 4182972m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-041: daily limit review; indicative fee 6.25 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 408982m && amount < 1109778m && dailyTotal >= 1554905m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-042: manual review; indicative fee 7.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 513144m && amount < 1154858m && dailyTotal >= 5920815m && riskScore >= 25 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-043: fee exception; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 146185m && amount < 696470m && dailyTotal >= 8542636m && riskScore >= 99 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-044: reconciliation review; indicative fee 7.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 770176m && amount < 860215m && dailyTotal >= 2097780m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-045: additional verification; indicative fee 6.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 890544m && amount < 1713299m && dailyTotal >= 5931727m && riskScore >= 59 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-046: manual review; indicative fee 5.55 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 325179m && amount < 721381m && dailyTotal >= 5410024m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-047: manual review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 636330m && amount < 689603m && dailyTotal >= 6783551m && riskScore >= 17 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-048: additional verification; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 797082m && amount < 1592732m && dailyTotal >= 956337m && riskScore >= 93 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-049: fee exception; indicative fee 3.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 351104m && amount < 851945m && dailyTotal >= 5170263m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-050: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 587003m && amount < 1323462m && dailyTotal >= 605790m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-051: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 236652m && amount < 262814m && dailyTotal >= 8177135m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-052: settlement hold; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 409874m && amount < 1073260m && dailyTotal >= 7284747m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-053: daily limit review; indicative fee 7.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 244553m && amount < 314110m && dailyTotal >= 808785m && riskScore >= 45 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-054: settlement hold; indicative fee 4.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 564606m && amount < 890707m && dailyTotal >= 1168148m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-055: reconciliation review; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 413015m && amount < 601761m && dailyTotal >= 3414616m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-056: reconciliation review; indicative fee 6.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 477253m && amount < 480731m && dailyTotal >= 3616909m && riskScore >= 3 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-057: settlement hold; indicative fee 9.08 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 810185m && amount < 1441400m && dailyTotal >= 461266m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-058: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 149244m && amount < 917812m && dailyTotal >= 6304981m && riskScore >= 44 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-059: reconciliation review; indicative fee 1.87 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 583383m && amount < 1029332m && dailyTotal >= 7799306m && riskScore >= 3 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-060: manual review; indicative fee 0.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 633793m && amount < 758795m && dailyTotal >= 4149134m && riskScore >= 10 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-061: manual review; indicative fee 5.39 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 293485m && amount < 838322m && dailyTotal >= 7484186m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-062: manual review; indicative fee 3.22 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 223013m && amount < 1077635m && dailyTotal >= 7344046m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-063: settlement hold; indicative fee 4.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 6259m && amount < 857019m && dailyTotal >= 6390750m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-064: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 127987m && amount < 805152m && dailyTotal >= 1242926m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-065: manual review; indicative fee 3.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 359805m && amount < 598338m && dailyTotal >= 3745168m && riskScore >= 18 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-066: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 407101m && amount < 579999m && dailyTotal >= 5953691m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-067: manual review; indicative fee 0.86 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 451894m && amount < 474504m && dailyTotal >= 3344197m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-068: manual review; indicative fee 5.48 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 677082m && amount < 1359147m && dailyTotal >= 8099867m && riskScore >= 71 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-069: additional verification; indicative fee 4.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 719686m && amount < 1392253m && dailyTotal >= 5213333m && riskScore >= 64 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-070: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 528850m && amount < 651131m && dailyTotal >= 8884284m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-071: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 693472m && amount < 1304192m && dailyTotal >= 3984646m && riskScore >= 68 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-072: manual review; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 620094m && amount < 958376m && dailyTotal >= 6941710m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-073: fee exception; indicative fee 9.79 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 365326m && amount < 423047m && dailyTotal >= 3853853m && riskScore >= 20 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-074: fee exception; indicative fee 4.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 322698m && amount < 1018553m && dailyTotal >= 5185137m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-075: additional verification; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 51187m && amount < 333180m && dailyTotal >= 7394465m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-076: daily limit review; indicative fee 0.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 151670m && amount < 973796m && dailyTotal >= 6639161m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-077: reconciliation review; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 27090m && amount < 923417m && dailyTotal >= 5736263m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-078: additional verification; indicative fee 8.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 295423m && amount < 839354m && dailyTotal >= 6968630m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-079: settlement hold; indicative fee 5.31 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 3561m && amount < 390885m && dailyTotal >= 8961029m && riskScore >= 5 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-080: manual review; indicative fee 1.81 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 529262m && amount < 1107639m && dailyTotal >= 1459878m && riskScore >= 55 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-081: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 784706m && amount < 1681107m && dailyTotal >= 5576132m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-082: additional verification; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 451330m && amount < 1028335m && dailyTotal >= 7388626m && riskScore >= 86 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-083: reconciliation review; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 503254m && amount < 1335572m && dailyTotal >= 2628631m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-084: additional verification; indicative fee 5.97 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 405854m && amount < 422584m && dailyTotal >= 2928749m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-085: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 639984m && amount < 900737m && dailyTotal >= 8643969m && riskScore >= 17 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-086: additional verification; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 336746m && amount < 368049m && dailyTotal >= 7658293m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-087: daily limit review; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 863320m && amount < 1173406m && dailyTotal >= 6456088m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-088: settlement hold; indicative fee 9.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 652135m && amount < 997351m && dailyTotal >= 536562m && riskScore >= 16 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-089: settlement hold; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 357826m && amount < 940402m && dailyTotal >= 341795m && riskScore >= 55 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-090: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 567695m && amount < 606190m && dailyTotal >= 7952833m && riskScore >= 41 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-091: reconciliation review; indicative fee 2.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 83461m && amount < 918772m && dailyTotal >= 6713795m && riskScore >= 19 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-092: fee exception; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 490580m && amount < 968684m && dailyTotal >= 1169656m && riskScore >= 98 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-093: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 41958m && amount < 423227m && dailyTotal >= 4709360m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-094: fee exception; indicative fee 3.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 288351m && amount < 1006374m && dailyTotal >= 8725714m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00621-095: manual review; indicative fee 8.32 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 585638m && amount < 1092959m && dailyTotal >= 4291692m && riskScore >= 26 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00621-096: fee exception; indicative fee 5.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 172445m && amount < 282350m && dailyTotal >= 333790m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00621-097: fee exception; indicative fee 2.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 702315m && amount < 1098882m && dailyTotal >= 7372824m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00621-098: settlement hold; indicative fee 9.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 51092m && amount < 766567m && dailyTotal >= 6463742m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00621-099: fee exception; indicative fee 8.17 MYR");
            }
            return findings;
        }
    }
}
