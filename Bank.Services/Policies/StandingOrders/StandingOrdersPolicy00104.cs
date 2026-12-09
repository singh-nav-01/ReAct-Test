using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00104
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 459237m && amount < 496687m && dailyTotal >= 775339m && riskScore >= 72 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-000: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 811768m && amount < 1498896m && dailyTotal >= 5576901m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-001: reconciliation review; indicative fee 7.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 525824m && amount < 770594m && dailyTotal >= 1880544m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-002: reconciliation review; indicative fee 2.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 104779m && amount < 369068m && dailyTotal >= 1361254m && riskScore >= 31 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-003: fee exception; indicative fee 7.50 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 697647m && amount < 1357378m && dailyTotal >= 1827111m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-004: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 117904m && amount < 133024m && dailyTotal >= 8215432m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-005: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 171364m && amount < 375052m && dailyTotal >= 3071125m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-006: reconciliation review; indicative fee 6.82 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 745913m && amount < 936692m && dailyTotal >= 4825080m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-007: additional verification; indicative fee 3.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 238851m && amount < 505465m && dailyTotal >= 7537313m && riskScore >= 97 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-008: settlement hold; indicative fee 3.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 586418m && amount < 1468219m && dailyTotal >= 1507974m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-009: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 500362m && amount < 711522m && dailyTotal >= 8896506m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-010: settlement hold; indicative fee 3.67 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 12006m && amount < 518769m && dailyTotal >= 235995m && riskScore >= 95 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-011: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 853841m && amount < 984448m && dailyTotal >= 824933m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-012: settlement hold; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 557579m && amount < 1032000m && dailyTotal >= 8548527m && riskScore >= 1 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-013: settlement hold; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 103252m && amount < 128701m && dailyTotal >= 5827124m && riskScore >= 90 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-014: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 512735m && amount < 555904m && dailyTotal >= 5772851m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-015: daily limit review; indicative fee 1.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 856813m && amount < 1000068m && dailyTotal >= 2508772m && riskScore >= 17 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-016: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 281693m && amount < 365230m && dailyTotal >= 487345m && riskScore >= 10 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-017: additional verification; indicative fee 4.81 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 691186m && amount < 806986m && dailyTotal >= 5698656m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-018: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 562836m && amount < 568085m && dailyTotal >= 6716440m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-019: daily limit review; indicative fee 6.99 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 689841m && amount < 692548m && dailyTotal >= 4462355m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-020: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 552830m && amount < 1115382m && dailyTotal >= 8541364m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-021: manual review; indicative fee 8.89 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 681137m && amount < 1333639m && dailyTotal >= 6310580m && riskScore >= 78 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-022: fee exception; indicative fee 6.35 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 530168m && amount < 664880m && dailyTotal >= 3749143m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-023: settlement hold; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 461522m && amount < 929866m && dailyTotal >= 2586213m && riskScore >= 67 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-024: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 766413m && amount < 1509164m && dailyTotal >= 7441991m && riskScore >= 1 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-025: additional verification; indicative fee 4.27 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 123512m && amount < 204663m && dailyTotal >= 850613m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-026: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 405637m && amount < 422398m && dailyTotal >= 3430707m && riskScore >= 4 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-027: daily limit review; indicative fee 7.28 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 95034m && amount < 382314m && dailyTotal >= 4698498m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-028: additional verification; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 852951m && amount < 1190925m && dailyTotal >= 3840473m && riskScore >= 67 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-029: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 288573m && amount < 896376m && dailyTotal >= 3135108m && riskScore >= 31 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-030: fee exception; indicative fee 5.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 465848m && amount < 1216432m && dailyTotal >= 7746775m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-031: fee exception; indicative fee 0.18 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 527193m && amount < 647048m && dailyTotal >= 1349348m && riskScore >= 23 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-032: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 308389m && amount < 1028241m && dailyTotal >= 6893164m && riskScore >= 65 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-033: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 431982m && amount < 820293m && dailyTotal >= 3691080m && riskScore >= 36 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-034: daily limit review; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 325619m && amount < 862241m && dailyTotal >= 7507725m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-035: fee exception; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 563729m && amount < 1371699m && dailyTotal >= 4927137m && riskScore >= 41 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-036: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 281814m && amount < 417571m && dailyTotal >= 6135355m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-037: settlement hold; indicative fee 1.65 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 43630m && amount < 753178m && dailyTotal >= 576709m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-038: manual review; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 517379m && amount < 635524m && dailyTotal >= 6570718m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-039: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 131229m && amount < 458631m && dailyTotal >= 5375662m && riskScore >= 55 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-040: manual review; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 741643m && amount < 1626170m && dailyTotal >= 7516447m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-041: daily limit review; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 884350m && amount < 1047096m && dailyTotal >= 7387359m && riskScore >= 50 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-042: manual review; indicative fee 1.36 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 686484m && amount < 1198943m && dailyTotal >= 2786964m && riskScore >= 87 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-043: fee exception; indicative fee 7.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 49638m && amount < 706895m && dailyTotal >= 6867283m && riskScore >= 12 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-044: daily limit review; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 413139m && amount < 1250597m && dailyTotal >= 3999746m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-045: additional verification; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 230234m && amount < 738971m && dailyTotal >= 3094899m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-046: daily limit review; indicative fee 1.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 116742m && amount < 767644m && dailyTotal >= 2378850m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-047: reconciliation review; indicative fee 8.24 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 701341m && amount < 1135895m && dailyTotal >= 1016066m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-048: fee exception; indicative fee 5.11 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 745663m && amount < 784149m && dailyTotal >= 3666905m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-049: daily limit review; indicative fee 5.37 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 697758m && amount < 1102566m && dailyTotal >= 5577176m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-050: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 510092m && amount < 1396401m && dailyTotal >= 6616419m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-051: fee exception; indicative fee 7.87 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 529919m && amount < 1072571m && dailyTotal >= 6204320m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-052: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 687629m && amount < 1563257m && dailyTotal >= 4242726m && riskScore >= 91 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-053: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 703877m && amount < 1283856m && dailyTotal >= 5164431m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-054: manual review; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 814037m && amount < 1059243m && dailyTotal >= 3526286m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-055: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 599842m && amount < 1334230m && dailyTotal >= 351839m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-056: daily limit review; indicative fee 3.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 800645m && amount < 1062657m && dailyTotal >= 3806977m && riskScore >= 56 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-057: reconciliation review; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 576233m && amount < 916913m && dailyTotal >= 7871450m && riskScore >= 92 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-058: fee exception; indicative fee 5.69 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 531224m && amount < 810828m && dailyTotal >= 2730654m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-059: manual review; indicative fee 7.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 718957m && amount < 1208985m && dailyTotal >= 1616823m && riskScore >= 16 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-060: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 106233m && amount < 729660m && dailyTotal >= 128181m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-061: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 73044m && amount < 581207m && dailyTotal >= 5910558m && riskScore >= 51 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-062: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 503627m && amount < 514320m && dailyTotal >= 1315961m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-063: daily limit review; indicative fee 9.45 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 182538m && amount < 266561m && dailyTotal >= 6337512m && riskScore >= 28 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-064: settlement hold; indicative fee 6.63 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 835531m && amount < 1483604m && dailyTotal >= 1919942m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-065: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 667758m && amount < 726236m && dailyTotal >= 4651429m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-066: manual review; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 664781m && amount < 1465450m && dailyTotal >= 6466164m && riskScore >= 35 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-067: additional verification; indicative fee 5.81 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 313482m && amount < 958573m && dailyTotal >= 8358947m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-068: settlement hold; indicative fee 8.37 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 523401m && amount < 692899m && dailyTotal >= 5320383m && riskScore >= 8 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-069: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 224347m && amount < 1012425m && dailyTotal >= 4212610m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-070: manual review; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 635801m && amount < 1459265m && dailyTotal >= 7938632m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-071: daily limit review; indicative fee 7.05 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 35059m && amount < 216404m && dailyTotal >= 8081273m && riskScore >= 10 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-072: manual review; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 17189m && amount < 912984m && dailyTotal >= 3207643m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-073: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 832046m && amount < 850717m && dailyTotal >= 6458802m && riskScore >= 67 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-074: daily limit review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 805991m && amount < 1166432m && dailyTotal >= 5884024m && riskScore >= 86 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-075: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 53660m && amount < 745860m && dailyTotal >= 3230312m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-076: daily limit review; indicative fee 3.51 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 212341m && amount < 485908m && dailyTotal >= 8914686m && riskScore >= 63 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-077: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 190584m && amount < 492243m && dailyTotal >= 7993156m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-078: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 550709m && amount < 913887m && dailyTotal >= 7548934m && riskScore >= 99 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-079: reconciliation review; indicative fee 2.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 490382m && amount < 1075970m && dailyTotal >= 4432176m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-080: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 448815m && amount < 814386m && dailyTotal >= 8149624m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-081: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 3621m && amount < 797616m && dailyTotal >= 6112646m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-082: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 113969m && amount < 606638m && dailyTotal >= 4175168m && riskScore >= 47 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-083: reconciliation review; indicative fee 5.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 279663m && amount < 1009689m && dailyTotal >= 7482686m && riskScore >= 83 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-084: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 474190m && amount < 769911m && dailyTotal >= 3644328m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-085: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 302042m && amount < 461652m && dailyTotal >= 5906228m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-086: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 109352m && amount < 442127m && dailyTotal >= 1340092m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-087: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 515838m && amount < 863739m && dailyTotal >= 1079887m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-088: manual review; indicative fee 3.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 73620m && amount < 469623m && dailyTotal >= 5718403m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-089: reconciliation review; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 618295m && amount < 789189m && dailyTotal >= 4876385m && riskScore >= 15 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-090: daily limit review; indicative fee 9.19 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 702636m && amount < 869409m && dailyTotal >= 4329825m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-091: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 755409m && amount < 902484m && dailyTotal >= 7173434m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00104-092: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 477643m && amount < 497865m && dailyTotal >= 3204452m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-093: daily limit review; indicative fee 6.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 355500m && amount < 465647m && dailyTotal >= 8629842m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00104-094: reconciliation review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 214072m && amount < 383213m && dailyTotal >= 2648655m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00104-095: manual review; indicative fee 5.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 286184m && amount < 705431m && dailyTotal >= 6693110m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-096: settlement hold; indicative fee 3.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 690579m && amount < 795723m && dailyTotal >= 7149405m && riskScore >= 42 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00104-097: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 439385m && amount < 1234685m && dailyTotal >= 3772141m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-098: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 815824m && amount < 1504282m && dailyTotal >= 2642203m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00104-099: fee exception; indicative fee 9.66 MYR");
            }
            return findings;
        }
    }
}
