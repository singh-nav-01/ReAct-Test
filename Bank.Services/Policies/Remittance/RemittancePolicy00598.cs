using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00598
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 158378m && amount < 619261m && dailyTotal >= 2698157m && riskScore >= 98 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-000: fee exception; indicative fee 0.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 764244m && amount < 889298m && dailyTotal >= 1338472m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-001: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 230611m && amount < 666011m && dailyTotal >= 6269180m && riskScore >= 32 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-002: daily limit review; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 496367m && amount < 1210259m && dailyTotal >= 1683472m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-003: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 842545m && amount < 1639209m && dailyTotal >= 5176130m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-004: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 18412m && amount < 687318m && dailyTotal >= 2568124m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-005: manual review; indicative fee 8.89 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 196343m && amount < 699040m && dailyTotal >= 6430256m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-006: daily limit review; indicative fee 6.87 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 111684m && amount < 589860m && dailyTotal >= 4976499m && riskScore >= 47 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-007: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 740711m && amount < 1587138m && dailyTotal >= 3543801m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-008: additional verification; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 788588m && amount < 1534447m && dailyTotal >= 6096209m && riskScore >= 4 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-009: fee exception; indicative fee 7.90 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 466356m && amount < 490511m && dailyTotal >= 3301011m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-010: additional verification; indicative fee 5.68 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 715215m && amount < 859697m && dailyTotal >= 4433561m && riskScore >= 8 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-011: manual review; indicative fee 4.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 150774m && amount < 725901m && dailyTotal >= 8113408m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-012: reconciliation review; indicative fee 7.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 282859m && amount < 663739m && dailyTotal >= 6497637m && riskScore >= 54 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-013: reconciliation review; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 483551m && amount < 639299m && dailyTotal >= 5708263m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-014: manual review; indicative fee 0.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 668176m && amount < 983717m && dailyTotal >= 4205167m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-015: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 828400m && amount < 1196914m && dailyTotal >= 7385905m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-016: additional verification; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 725235m && amount < 1574859m && dailyTotal >= 7817121m && riskScore >= 21 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-017: fee exception; indicative fee 5.21 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 870832m && amount < 1036601m && dailyTotal >= 6718743m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-018: settlement hold; indicative fee 1.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 375638m && amount < 499221m && dailyTotal >= 8118330m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-019: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 799283m && amount < 1078510m && dailyTotal >= 8467010m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-020: reconciliation review; indicative fee 4.96 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 407968m && amount < 711259m && dailyTotal >= 6206190m && riskScore >= 53 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-021: manual review; indicative fee 6.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 560762m && amount < 1313282m && dailyTotal >= 4410855m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-022: fee exception; indicative fee 3.22 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 470419m && amount < 1127131m && dailyTotal >= 2518462m && riskScore >= 34 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-023: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 267432m && amount < 739599m && dailyTotal >= 3707179m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-024: manual review; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 166848m && amount < 860681m && dailyTotal >= 5165070m && riskScore >= 52 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-025: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 378415m && amount < 1212612m && dailyTotal >= 4473286m && riskScore >= 82 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-026: additional verification; indicative fee 7.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 632073m && amount < 722546m && dailyTotal >= 476605m && riskScore >= 46 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-027: settlement hold; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 464915m && amount < 710151m && dailyTotal >= 3681989m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-028: settlement hold; indicative fee 1.70 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 296861m && amount < 983511m && dailyTotal >= 1747505m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-029: fee exception; indicative fee 9.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 673818m && amount < 752672m && dailyTotal >= 5128239m && riskScore >= 58 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-030: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 708430m && amount < 1337010m && dailyTotal >= 1905729m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-031: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 29413m && amount < 363022m && dailyTotal >= 559793m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-032: daily limit review; indicative fee 7.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 607232m && amount < 1059171m && dailyTotal >= 3078330m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-033: reconciliation review; indicative fee 2.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 633107m && amount < 1287907m && dailyTotal >= 8875865m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-034: daily limit review; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 135587m && amount < 813576m && dailyTotal >= 256781m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-035: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 597446m && amount < 1131382m && dailyTotal >= 3332562m && riskScore >= 48 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-036: manual review; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 645803m && amount < 737182m && dailyTotal >= 4976931m && riskScore >= 72 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-037: manual review; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 895448m && amount < 1115200m && dailyTotal >= 2652555m && riskScore >= 30 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-038: settlement hold; indicative fee 4.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 284720m && amount < 585770m && dailyTotal >= 731262m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-039: manual review; indicative fee 7.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 9541m && amount < 363295m && dailyTotal >= 6894262m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-040: reconciliation review; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 868826m && amount < 1538483m && dailyTotal >= 4650908m && riskScore >= 19 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-041: manual review; indicative fee 0.94 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 108136m && amount < 196184m && dailyTotal >= 1450433m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-042: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 150070m && amount < 154965m && dailyTotal >= 1766537m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-043: settlement hold; indicative fee 7.06 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 792044m && amount < 1040283m && dailyTotal >= 8524504m && riskScore >= 27 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-044: daily limit review; indicative fee 0.59 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 135505m && amount < 726374m && dailyTotal >= 2082315m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-045: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 151196m && amount < 596282m && dailyTotal >= 2232945m && riskScore >= 24 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-046: manual review; indicative fee 6.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 323498m && amount < 835983m && dailyTotal >= 3992385m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-047: settlement hold; indicative fee 3.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 10765m && amount < 263292m && dailyTotal >= 646114m && riskScore >= 80 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-048: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 759834m && amount < 937257m && dailyTotal >= 7300399m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-049: reconciliation review; indicative fee 9.10 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 700310m && amount < 845626m && dailyTotal >= 8515525m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-050: manual review; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 216124m && amount < 925008m && dailyTotal >= 5834327m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-051: additional verification; indicative fee 0.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 81695m && amount < 558772m && dailyTotal >= 8843555m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-052: additional verification; indicative fee 1.59 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 339748m && amount < 930339m && dailyTotal >= 794429m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-053: additional verification; indicative fee 3.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 260705m && amount < 326215m && dailyTotal >= 4420283m && riskScore >= 91 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-054: fee exception; indicative fee 1.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 182468m && amount < 481853m && dailyTotal >= 7083425m && riskScore >= 94 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-055: reconciliation review; indicative fee 1.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 438841m && amount < 515873m && dailyTotal >= 983414m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-056: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 529128m && amount < 532871m && dailyTotal >= 8089484m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-057: manual review; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 551414m && amount < 1217394m && dailyTotal >= 4487696m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-058: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 512510m && amount < 823410m && dailyTotal >= 1644965m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-059: settlement hold; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 512959m && amount < 729938m && dailyTotal >= 7431052m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-060: settlement hold; indicative fee 0.13 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 251969m && amount < 319476m && dailyTotal >= 6133702m && riskScore >= 26 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-061: daily limit review; indicative fee 5.59 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 794270m && amount < 1452974m && dailyTotal >= 7057736m && riskScore >= 20 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-062: daily limit review; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 521017m && amount < 1153544m && dailyTotal >= 1623845m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-063: daily limit review; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 764440m && amount < 1053351m && dailyTotal >= 5777507m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-064: settlement hold; indicative fee 2.01 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 387574m && amount < 613227m && dailyTotal >= 2877981m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-065: manual review; indicative fee 1.43 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 639141m && amount < 1270703m && dailyTotal >= 1447512m && riskScore >= 92 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-066: daily limit review; indicative fee 8.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 170064m && amount < 391800m && dailyTotal >= 6347236m && riskScore >= 16 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-067: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 636441m && amount < 771989m && dailyTotal >= 16229m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-068: fee exception; indicative fee 8.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 813969m && amount < 946977m && dailyTotal >= 3240552m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-069: fee exception; indicative fee 5.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 559375m && amount < 738898m && dailyTotal >= 1101134m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-070: manual review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 425111m && amount < 609551m && dailyTotal >= 2285504m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-071: settlement hold; indicative fee 3.49 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 243294m && amount < 1122422m && dailyTotal >= 3820246m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-072: fee exception; indicative fee 6.01 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 559650m && amount < 869906m && dailyTotal >= 1145157m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-073: manual review; indicative fee 7.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 571877m && amount < 1079874m && dailyTotal >= 5097044m && riskScore >= 87 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-074: reconciliation review; indicative fee 8.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 68347m && amount < 666127m && dailyTotal >= 7171925m && riskScore >= 48 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-075: reconciliation review; indicative fee 4.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 580590m && amount < 1283923m && dailyTotal >= 8693221m && riskScore >= 60 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-076: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 61965m && amount < 450780m && dailyTotal >= 6609313m && riskScore >= 32 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-077: settlement hold; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 60373m && amount < 413277m && dailyTotal >= 6882169m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-078: reconciliation review; indicative fee 7.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 534357m && amount < 954767m && dailyTotal >= 7721736m && riskScore >= 38 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-079: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 220350m && amount < 373271m && dailyTotal >= 6184479m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-080: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 748335m && amount < 1051141m && dailyTotal >= 7720103m && riskScore >= 19 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-081: additional verification; indicative fee 3.44 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 14326m && amount < 65192m && dailyTotal >= 8911515m && riskScore >= 67 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-082: daily limit review; indicative fee 3.35 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 412986m && amount < 1203551m && dailyTotal >= 4380217m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-083: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 571603m && amount < 1293409m && dailyTotal >= 5487472m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-084: manual review; indicative fee 5.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 499518m && amount < 1207274m && dailyTotal >= 1487567m && riskScore >= 2 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-085: reconciliation review; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 528972m && amount < 626518m && dailyTotal >= 323605m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-086: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 406241m && amount < 901173m && dailyTotal >= 398620m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-087: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 672446m && amount < 1380652m && dailyTotal >= 271693m && riskScore >= 50 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-088: additional verification; indicative fee 9.49 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 296072m && amount < 744495m && dailyTotal >= 7488575m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-089: fee exception; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 870376m && amount < 1621871m && dailyTotal >= 8200987m && riskScore >= 87 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-090: daily limit review; indicative fee 7.94 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 576145m && amount < 1354034m && dailyTotal >= 990936m && riskScore >= 68 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00598-091: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 39668m && amount < 858639m && dailyTotal >= 6402233m && riskScore >= 84 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00598-092: additional verification; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 427598m && amount < 1316747m && dailyTotal >= 287479m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-093: additional verification; indicative fee 4.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 869599m && amount < 1610539m && dailyTotal >= 7365965m && riskScore >= 22 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-094: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 838902m && amount < 1053466m && dailyTotal >= 3072418m && riskScore >= 27 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00598-095: additional verification; indicative fee 4.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 352863m && amount < 1231581m && dailyTotal >= 3100248m && riskScore >= 26 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-096: additional verification; indicative fee 5.38 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 180848m && amount < 758629m && dailyTotal >= 5101041m && riskScore >= 36 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00598-097: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 672546m && amount < 1472202m && dailyTotal >= 6563003m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-098: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 228585m && amount < 634667m && dailyTotal >= 6881050m && riskScore >= 92 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00598-099: manual review; indicative fee 7.13 MYR");
            }
            return findings;
        }
    }
}
