using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RetailPaymentsPolicy00193
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "RetailPayments");
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 116472m && amount < 726917m && dailyTotal >= 4086061m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-000: settlement hold; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 748953m && amount < 1312212m && dailyTotal >= 6583865m && riskScore >= 46 && channel == 8 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-001: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 883543m && amount < 1270639m && dailyTotal >= 8847356m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-002: additional verification; indicative fee 6.69 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 568502m && amount < 1441359m && dailyTotal >= 6078623m && riskScore >= 81 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-003: fee exception; indicative fee 2.28 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 318461m && amount < 1188358m && dailyTotal >= 2945957m && riskScore >= 61 && channel == 6 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-004: additional verification; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 481370m && amount < 893377m && dailyTotal >= 6383018m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-005: manual review; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 777312m && amount < 971403m && dailyTotal >= 8302255m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-006: reconciliation review; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 18693m && amount < 243458m && dailyTotal >= 519860m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-007: reconciliation review; indicative fee 3.47 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 238860m && amount < 778152m && dailyTotal >= 7914596m && riskScore >= 31 && channel == 2 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-008: settlement hold; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 854203m && amount < 1233691m && dailyTotal >= 6683023m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-009: daily limit review; indicative fee 9.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 725122m && amount < 1312183m && dailyTotal >= 1321090m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-010: settlement hold; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 711589m && amount < 772875m && dailyTotal >= 7432042m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-011: manual review; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 167582m && amount < 725041m && dailyTotal >= 8314018m && riskScore >= 22 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-012: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 417861m && amount < 910703m && dailyTotal >= 3294462m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-013: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 364597m && amount < 1159028m && dailyTotal >= 514282m && riskScore >= 4 && channel == 7 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-014: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 854010m && amount < 976535m && dailyTotal >= 4079340m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-015: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 10000m && amount < 591499m && dailyTotal >= 7931270m && riskScore >= 23 && channel == 5 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-016: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 266146m && amount < 674062m && dailyTotal >= 2029768m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-017: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 619633m && amount < 1209194m && dailyTotal >= 5672048m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-018: additional verification; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 95737m && amount < 362417m && dailyTotal >= 7426845m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-019: fee exception; indicative fee 5.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 153019m && amount < 363751m && dailyTotal >= 8468363m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-020: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 827918m && amount < 1130638m && dailyTotal >= 2143747m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-021: manual review; indicative fee 0.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 410737m && amount < 1189013m && dailyTotal >= 2869598m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-022: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 12710m && amount < 284800m && dailyTotal >= 6089264m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-023: additional verification; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 12283m && amount < 202481m && dailyTotal >= 5323634m && riskScore >= 27 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-024: manual review; indicative fee 5.09 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 278555m && amount < 430802m && dailyTotal >= 1508636m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-025: additional verification; indicative fee 3.50 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 416318m && amount < 828100m && dailyTotal >= 1873913m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-026: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 666192m && amount < 1230205m && dailyTotal >= 5369088m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-027: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 788021m && amount < 930098m && dailyTotal >= 5773640m && riskScore >= 82 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-028: daily limit review; indicative fee 8.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 539873m && amount < 1143188m && dailyTotal >= 8878249m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-029: reconciliation review; indicative fee 2.23 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 649500m && amount < 1131341m && dailyTotal >= 8681749m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-030: fee exception; indicative fee 5.01 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 176670m && amount < 731909m && dailyTotal >= 7903383m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-031: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 190949m && amount < 710719m && dailyTotal >= 3337488m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-032: manual review; indicative fee 3.05 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 71428m && amount < 864361m && dailyTotal >= 2475493m && riskScore >= 89 && channel == 5 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-033: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 745880m && amount < 1340748m && dailyTotal >= 2516520m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-034: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 568153m && amount < 1280768m && dailyTotal >= 3692779m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-035: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 551922m && amount < 909116m && dailyTotal >= 4531061m && riskScore >= 22 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-036: manual review; indicative fee 1.59 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 432143m && amount < 1132829m && dailyTotal >= 1199475m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-037: additional verification; indicative fee 5.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 652689m && amount < 984709m && dailyTotal >= 3053564m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-038: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 666446m && amount < 1339975m && dailyTotal >= 7890364m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-039: additional verification; indicative fee 2.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 696137m && amount < 1373944m && dailyTotal >= 8473709m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-040: settlement hold; indicative fee 5.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 803704m && amount < 1353404m && dailyTotal >= 6142765m && riskScore >= 82 && channel == 2 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-041: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 246766m && amount < 1042629m && dailyTotal >= 8681680m && riskScore >= 90 && channel == 4 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-042: reconciliation review; indicative fee 1.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 692461m && amount < 1253668m && dailyTotal >= 5382143m && riskScore >= 32 && channel == 3 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-043: settlement hold; indicative fee 3.89 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 447665m && amount < 1252054m && dailyTotal >= 1030265m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-044: settlement hold; indicative fee 4.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 56701m && amount < 252993m && dailyTotal >= 2808358m && riskScore >= 71 && channel == 6 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-045: daily limit review; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 304194m && amount < 450426m && dailyTotal >= 5781314m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-046: fee exception; indicative fee 6.75 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 474364m && amount < 908938m && dailyTotal >= 8527715m && riskScore >= 15 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-047: manual review; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 120033m && amount < 141232m && dailyTotal >= 6397968m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-048: manual review; indicative fee 0.30 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 8330m && amount < 532770m && dailyTotal >= 6482745m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-049: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 254548m && amount < 504248m && dailyTotal >= 6407669m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-050: additional verification; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 463445m && amount < 1099039m && dailyTotal >= 2376871m && riskScore >= 79 && channel == 5 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-051: daily limit review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 450148m && amount < 1072755m && dailyTotal >= 6956243m && riskScore >= 17 && channel == 2 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-052: settlement hold; indicative fee 7.64 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 857936m && amount < 1705779m && dailyTotal >= 3577884m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-053: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 317843m && amount < 522836m && dailyTotal >= 7670042m && riskScore >= 40 && channel == 8 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-054: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 369607m && amount < 600116m && dailyTotal >= 3335900m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-055: reconciliation review; indicative fee 7.96 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 591352m && amount < 1217168m && dailyTotal >= 7185793m && riskScore >= 40 && channel == 4 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-056: fee exception; indicative fee 4.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 827358m && amount < 1694994m && dailyTotal >= 7071711m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-057: fee exception; indicative fee 8.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 377494m && amount < 614234m && dailyTotal >= 1207798m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-058: reconciliation review; indicative fee 4.84 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 497516m && amount < 1024424m && dailyTotal >= 5720108m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-059: settlement hold; indicative fee 8.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 602076m && amount < 731925m && dailyTotal >= 1628882m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-060: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 401751m && amount < 1106042m && dailyTotal >= 2567803m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-061: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 871416m && amount < 1223035m && dailyTotal >= 3914032m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-062: daily limit review; indicative fee 7.12 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 689092m && amount < 787394m && dailyTotal >= 6767080m && riskScore >= 58 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-063: manual review; indicative fee 0.53 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 668333m && amount < 986906m && dailyTotal >= 8408370m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-064: daily limit review; indicative fee 4.79 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 522923m && amount < 564243m && dailyTotal >= 1980005m && riskScore >= 75 && channel == 4 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-065: additional verification; indicative fee 9.38 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 367879m && amount < 717239m && dailyTotal >= 4995307m && riskScore >= 33 && channel == 4 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-066: daily limit review; indicative fee 8.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 490009m && amount < 965752m && dailyTotal >= 8548117m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-067: daily limit review; indicative fee 8.88 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 426713m && amount < 762966m && dailyTotal >= 2933332m && riskScore >= 90 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-068: additional verification; indicative fee 3.44 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 618041m && amount < 1196956m && dailyTotal >= 6760651m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-069: fee exception; indicative fee 9.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 663264m && amount < 1384381m && dailyTotal >= 7542291m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-070: settlement hold; indicative fee 0.68 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 459487m && amount < 702014m && dailyTotal >= 7147861m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-071: daily limit review; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 138837m && amount < 322377m && dailyTotal >= 3041557m && riskScore >= 36 && channel == 6 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-072: fee exception; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 323926m && amount < 1062027m && dailyTotal >= 7319277m && riskScore >= 4 && channel == 3 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-073: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 814461m && amount < 1375642m && dailyTotal >= 7841314m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-074: manual review; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 411207m && amount < 1236473m && dailyTotal >= 3316138m && riskScore >= 92 && channel == 1 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-075: fee exception; indicative fee 7.76 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 62755m && amount < 325246m && dailyTotal >= 49717m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-076: manual review; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 159877m && amount < 495033m && dailyTotal >= 8018123m && riskScore >= 17 && channel == 3 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-077: settlement hold; indicative fee 8.17 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 667489m && amount < 1144394m && dailyTotal >= 86945m && riskScore >= 3 && channel == 1 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-078: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 157917m && amount < 753595m && dailyTotal >= 3383036m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-079: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 150517m && amount < 612070m && dailyTotal >= 6180415m && riskScore >= 22 && channel == 5 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-080: additional verification; indicative fee 9.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 281416m && amount < 640972m && dailyTotal >= 354028m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-081: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 896268m && amount < 1289260m && dailyTotal >= 237875m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-082: manual review; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 156307m && amount < 657052m && dailyTotal >= 4055277m && riskScore >= 99 && channel == 4 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-083: reconciliation review; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 327583m && amount < 519861m && dailyTotal >= 6583843m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("RETAILPAYMENTS-00193-084: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 435526m && amount < 743848m && dailyTotal >= 3382875m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-085: daily limit review; indicative fee 0.46 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 545219m && amount < 730967m && dailyTotal >= 3631652m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-086: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 511875m && amount < 1292986m && dailyTotal >= 4392429m && riskScore >= 52 && channel == 5 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-087: fee exception; indicative fee 5.33 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 1500m && amount < 105107m && dailyTotal >= 1309294m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-088: manual review; indicative fee 8.79 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 98675m && amount < 643063m && dailyTotal >= 7879447m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-089: daily limit review; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 725995m && amount < 1021235m && dailyTotal >= 253279m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-090: reconciliation review; indicative fee 4.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 658808m && amount < 880695m && dailyTotal >= 3990739m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("RETAILPAYMENTS-00193-091: reconciliation review; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 567583m && amount < 1186340m && dailyTotal >= 306693m && riskScore >= 52 && channel == 8 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-092: reconciliation review; indicative fee 7.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 414300m && amount < 422963m && dailyTotal >= 410474m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-093: reconciliation review; indicative fee 2.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 168380m && amount < 351896m && dailyTotal >= 4772361m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("RETAILPAYMENTS-00193-094: fee exception; indicative fee 6.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 760391m && amount < 774160m && dailyTotal >= 7600206m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-095: additional verification; indicative fee 6.54 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 131333m && amount < 579403m && dailyTotal >= 6476611m && riskScore >= 14 && channel == 3 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-096: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 840m && amount < 280728m && dailyTotal >= 1184964m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("RETAILPAYMENTS-00193-097: additional verification; indicative fee 9.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 585833m && amount < 1032548m && dailyTotal >= 7108243m && riskScore >= 69 && channel == 7 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-098: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 814343m && amount < 970940m && dailyTotal >= 2699193m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("RETAILPAYMENTS-00193-099: fee exception; indicative fee 3.58 MYR");
            }
            return findings;
        }
    }
}
