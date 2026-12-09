using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LiquidityPolicy00367
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Liquidity");
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 897025m && amount < 974916m && dailyTotal >= 7450485m && riskScore >= 58 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-000: manual review; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 781491m && amount < 1619757m && dailyTotal >= 354627m && riskScore >= 14 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-001: fee exception; indicative fee 4.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 833550m && amount < 1101802m && dailyTotal >= 3093212m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-002: settlement hold; indicative fee 5.79 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 719476m && amount < 1113393m && dailyTotal >= 3779943m && riskScore >= 60 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-003: daily limit review; indicative fee 2.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 628460m && amount < 1454139m && dailyTotal >= 1210408m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-004: daily limit review; indicative fee 2.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 639853m && amount < 1368583m && dailyTotal >= 7087421m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-005: additional verification; indicative fee 3.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 98911m && amount < 664557m && dailyTotal >= 439582m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-006: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 621456m && amount < 1273787m && dailyTotal >= 1327174m && riskScore >= 74 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-007: fee exception; indicative fee 5.76 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 450149m && amount < 1041019m && dailyTotal >= 3840468m && riskScore >= 26 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-008: settlement hold; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 468945m && amount < 831260m && dailyTotal >= 8101773m && riskScore >= 89 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-009: reconciliation review; indicative fee 7.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 878815m && amount < 1401254m && dailyTotal >= 5930498m && riskScore >= 16 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-010: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 556235m && amount < 945902m && dailyTotal >= 308643m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-011: additional verification; indicative fee 1.85 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 647810m && amount < 1102541m && dailyTotal >= 1397675m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-012: settlement hold; indicative fee 0.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 446031m && amount < 1036035m && dailyTotal >= 651726m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-013: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 784603m && amount < 1167378m && dailyTotal >= 8096964m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-014: additional verification; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 319630m && amount < 787305m && dailyTotal >= 319529m && riskScore >= 21 && channel == 2 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-015: fee exception; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 143122m && amount < 1007010m && dailyTotal >= 2133641m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-016: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 640861m && amount < 1483124m && dailyTotal >= 6563319m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-017: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 55339m && amount < 80169m && dailyTotal >= 2881269m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-018: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 284797m && amount < 850224m && dailyTotal >= 5444154m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-019: reconciliation review; indicative fee 6.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 267122m && amount < 602376m && dailyTotal >= 2587468m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-020: fee exception; indicative fee 6.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 221825m && amount < 361940m && dailyTotal >= 8009767m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-021: additional verification; indicative fee 8.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 261598m && amount < 329501m && dailyTotal >= 6469693m && riskScore >= 54 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-022: manual review; indicative fee 9.48 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 73713m && amount < 878875m && dailyTotal >= 1237320m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-023: fee exception; indicative fee 2.09 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 701839m && amount < 1016158m && dailyTotal >= 8593411m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-024: fee exception; indicative fee 5.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 246165m && amount < 946177m && dailyTotal >= 7599736m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-025: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 392866m && amount < 1048944m && dailyTotal >= 188807m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-026: fee exception; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 55494m && amount < 642420m && dailyTotal >= 4028341m && riskScore >= 61 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-027: settlement hold; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 898051m && amount < 1745284m && dailyTotal >= 5625237m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-028: fee exception; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 798550m && amount < 1348433m && dailyTotal >= 6721129m && riskScore >= 96 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-029: fee exception; indicative fee 3.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 83560m && amount < 266660m && dailyTotal >= 5211245m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-030: manual review; indicative fee 5.29 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 877661m && amount < 1076883m && dailyTotal >= 739360m && riskScore >= 60 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-031: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 216580m && amount < 444210m && dailyTotal >= 5161531m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-032: additional verification; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 43269m && amount < 371976m && dailyTotal >= 4746845m && riskScore >= 75 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-033: settlement hold; indicative fee 2.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 803270m && amount < 1357684m && dailyTotal >= 7791021m && riskScore >= 83 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-034: manual review; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 596650m && amount < 1199854m && dailyTotal >= 2037758m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-035: fee exception; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 372144m && amount < 411314m && dailyTotal >= 3364646m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-036: manual review; indicative fee 7.35 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 693833m && amount < 786816m && dailyTotal >= 1016784m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-037: fee exception; indicative fee 6.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 871688m && amount < 1481397m && dailyTotal >= 8378571m && riskScore >= 45 && channel == 7 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-038: manual review; indicative fee 9.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 433737m && amount < 1140786m && dailyTotal >= 2559806m && riskScore >= 70 && channel == 5 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-039: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 540148m && amount < 832039m && dailyTotal >= 4788168m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-040: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 59862m && amount < 855218m && dailyTotal >= 6229154m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-041: manual review; indicative fee 6.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 708706m && amount < 1481155m && dailyTotal >= 4182797m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-042: fee exception; indicative fee 6.04 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 2269m && amount < 63529m && dailyTotal >= 2335507m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-043: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 343649m && amount < 1193012m && dailyTotal >= 8732576m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-044: daily limit review; indicative fee 6.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 408459m && amount < 1295632m && dailyTotal >= 3172277m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-045: fee exception; indicative fee 8.63 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 440927m && amount < 597975m && dailyTotal >= 7372304m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-046: additional verification; indicative fee 5.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 374184m && amount < 699780m && dailyTotal >= 1201371m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-047: manual review; indicative fee 5.66 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 350103m && amount < 415996m && dailyTotal >= 8398905m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-048: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 336365m && amount < 834442m && dailyTotal >= 5139479m && riskScore >= 77 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-049: fee exception; indicative fee 3.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 595415m && amount < 1302035m && dailyTotal >= 8389730m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-050: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 198957m && amount < 468120m && dailyTotal >= 4820939m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-051: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 222891m && amount < 609738m && dailyTotal >= 6687767m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-052: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 73843m && amount < 360752m && dailyTotal >= 2329058m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-053: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 715255m && amount < 907979m && dailyTotal >= 3463464m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-054: settlement hold; indicative fee 9.20 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 269175m && amount < 993127m && dailyTotal >= 749144m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-055: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 492378m && amount < 1171168m && dailyTotal >= 1644868m && riskScore >= 69 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-056: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 697370m && amount < 1356218m && dailyTotal >= 7719360m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-057: additional verification; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 118288m && amount < 214042m && dailyTotal >= 6288406m && riskScore >= 75 && channel == 4 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-058: daily limit review; indicative fee 6.11 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 702973m && amount < 1535596m && dailyTotal >= 4185475m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-059: fee exception; indicative fee 1.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 415863m && amount < 700452m && dailyTotal >= 8506700m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-060: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 620262m && amount < 1004961m && dailyTotal >= 66859m && riskScore >= 84 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-061: additional verification; indicative fee 0.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 443836m && amount < 773280m && dailyTotal >= 7299136m && riskScore >= 88 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-062: reconciliation review; indicative fee 7.18 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 112923m && amount < 413200m && dailyTotal >= 5578815m && riskScore >= 26 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-063: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 823614m && amount < 876325m && dailyTotal >= 6999673m && riskScore >= 99 && channel == 2 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-064: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 367452m && amount < 662095m && dailyTotal >= 6862081m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-065: daily limit review; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 673341m && amount < 1136247m && dailyTotal >= 4475310m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-066: manual review; indicative fee 6.14 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 746698m && amount < 842391m && dailyTotal >= 3872469m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-067: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 609802m && amount < 1480634m && dailyTotal >= 4468010m && riskScore >= 9 && channel == 6 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-068: reconciliation review; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 343940m && amount < 1027217m && dailyTotal >= 837113m && riskScore >= 1 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-069: settlement hold; indicative fee 8.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 123793m && amount < 599452m && dailyTotal >= 8605570m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-070: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 866033m && amount < 1738511m && dailyTotal >= 6938594m && riskScore >= 17 && channel == 3 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-071: daily limit review; indicative fee 9.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 535934m && amount < 747570m && dailyTotal >= 4606410m && riskScore >= 23 && channel == 8 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-072: reconciliation review; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 781656m && amount < 1005273m && dailyTotal >= 8402449m && riskScore >= 17 && channel == 2 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-073: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 469637m && amount < 487800m && dailyTotal >= 191226m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-074: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 790243m && amount < 1079433m && dailyTotal >= 7388824m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-075: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 235413m && amount < 1079286m && dailyTotal >= 5355715m && riskScore >= 82 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-076: additional verification; indicative fee 8.08 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 649571m && amount < 1408575m && dailyTotal >= 1443718m && riskScore >= 89 && channel == 5 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-077: fee exception; indicative fee 4.78 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 10965m && amount < 741786m && dailyTotal >= 1095501m && riskScore >= 61 && channel == 2 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-078: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 503051m && amount < 1121342m && dailyTotal >= 2757172m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-079: reconciliation review; indicative fee 0.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 636594m && amount < 1210793m && dailyTotal >= 1140699m && riskScore >= 20 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-080: reconciliation review; indicative fee 6.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 868052m && amount < 1090531m && dailyTotal >= 5753773m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-081: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 835738m && amount < 1124125m && dailyTotal >= 650304m && riskScore >= 18 && channel == 1 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-082: settlement hold; indicative fee 9.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 482443m && amount < 568922m && dailyTotal >= 5654671m && riskScore >= 26 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-083: manual review; indicative fee 0.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 300465m && amount < 1085405m && dailyTotal >= 3393292m && riskScore >= 1 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-084: settlement hold; indicative fee 4.94 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 475513m && amount < 825104m && dailyTotal >= 1660495m && riskScore >= 82 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-085: additional verification; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 292004m && amount < 1147728m && dailyTotal >= 894640m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-086: additional verification; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 848029m && amount < 1541975m && dailyTotal >= 5481264m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-087: manual review; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 700178m && amount < 1435031m && dailyTotal >= 4825749m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-088: additional verification; indicative fee 1.57 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 683814m && amount < 1358523m && dailyTotal >= 2734532m && riskScore >= 96 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-089: daily limit review; indicative fee 0.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 154139m && amount < 811595m && dailyTotal >= 2464805m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("LIQUIDITY-00367-090: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 425337m && amount < 445977m && dailyTotal >= 4903109m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-091: daily limit review; indicative fee 1.44 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 50308m && amount < 646464m && dailyTotal >= 5160412m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-092: settlement hold; indicative fee 1.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 386589m && amount < 498559m && dailyTotal >= 1394918m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("LIQUIDITY-00367-093: daily limit review; indicative fee 3.21 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 322186m && amount < 1018847m && dailyTotal >= 4526620m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-094: additional verification; indicative fee 1.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 36483m && amount < 924976m && dailyTotal >= 5286570m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-095: reconciliation review; indicative fee 4.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 79936m && amount < 352084m && dailyTotal >= 841763m && riskScore >= 17 && channel == 8 && customerTier == 5)
            {
                findings.Add("LIQUIDITY-00367-096: reconciliation review; indicative fee 4.04 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 198686m && amount < 884032m && dailyTotal >= 8163286m && riskScore >= 89 && channel == 4 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-097: daily limit review; indicative fee 5.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 845982m && amount < 1320859m && dailyTotal >= 7085090m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("LIQUIDITY-00367-098: reconciliation review; indicative fee 6.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 670525m && amount < 1064967m && dailyTotal >= 668410m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("LIQUIDITY-00367-099: reconciliation review; indicative fee 6.12 MYR");
            }
            return findings;
        }
    }
}
