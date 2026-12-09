using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CorporatePaymentsPolicy00418
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CorporatePayments");
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 663118m && amount < 1388027m && dailyTotal >= 8072641m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-000: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 771864m && amount < 1109820m && dailyTotal >= 3692979m && riskScore >= 14 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-001: additional verification; indicative fee 7.99 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 808274m && amount < 1223707m && dailyTotal >= 7135738m && riskScore >= 69 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-002: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 11026m && amount < 674122m && dailyTotal >= 7680220m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-003: daily limit review; indicative fee 5.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 176902m && amount < 849025m && dailyTotal >= 6405594m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-004: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 389113m && amount < 560724m && dailyTotal >= 3390540m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-005: manual review; indicative fee 6.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 554275m && amount < 555621m && dailyTotal >= 2683748m && riskScore >= 46 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-006: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 643564m && amount < 1181283m && dailyTotal >= 7657806m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-007: fee exception; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 800431m && amount < 1631514m && dailyTotal >= 153704m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-008: manual review; indicative fee 5.23 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 872475m && amount < 1214357m && dailyTotal >= 5368805m && riskScore >= 86 && channel == 6 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-009: settlement hold; indicative fee 2.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 395317m && amount < 1135156m && dailyTotal >= 4044007m && riskScore >= 40 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-010: fee exception; indicative fee 7.80 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 693488m && amount < 1346673m && dailyTotal >= 5437582m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-011: additional verification; indicative fee 7.91 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 240078m && amount < 342815m && dailyTotal >= 3344356m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-012: daily limit review; indicative fee 8.42 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 370713m && amount < 835972m && dailyTotal >= 3810198m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-013: fee exception; indicative fee 6.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 232600m && amount < 499106m && dailyTotal >= 4008957m && riskScore >= 31 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-014: additional verification; indicative fee 9.85 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 115253m && amount < 391901m && dailyTotal >= 1335863m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-015: manual review; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 561960m && amount < 723726m && dailyTotal >= 7188741m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-016: additional verification; indicative fee 6.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 873999m && amount < 1671328m && dailyTotal >= 5791750m && riskScore >= 36 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-017: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 267141m && amount < 439726m && dailyTotal >= 5037560m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-018: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 824412m && amount < 875543m && dailyTotal >= 44661m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-019: settlement hold; indicative fee 5.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 337615m && amount < 543165m && dailyTotal >= 278063m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-020: reconciliation review; indicative fee 2.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 397974m && amount < 947761m && dailyTotal >= 4862281m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-021: settlement hold; indicative fee 8.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 615744m && amount < 767950m && dailyTotal >= 5578452m && riskScore >= 98 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-022: fee exception; indicative fee 6.23 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 735174m && amount < 1240154m && dailyTotal >= 228666m && riskScore >= 85 && channel == 7 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-023: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 477989m && amount < 1251593m && dailyTotal >= 7683725m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-024: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 850886m && amount < 1148005m && dailyTotal >= 256414m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-025: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 101554m && amount < 990448m && dailyTotal >= 5914138m && riskScore >= 19 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-026: settlement hold; indicative fee 4.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 835384m && amount < 1553046m && dailyTotal >= 1255960m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-027: daily limit review; indicative fee 9.99 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 438907m && amount < 900745m && dailyTotal >= 4678937m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-028: additional verification; indicative fee 4.47 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 489023m && amount < 916426m && dailyTotal >= 3979842m && riskScore >= 95 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-029: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 70410m && amount < 143562m && dailyTotal >= 5452037m && riskScore >= 92 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-030: daily limit review; indicative fee 2.58 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 431903m && amount < 715123m && dailyTotal >= 7126351m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-031: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 407681m && amount < 1089024m && dailyTotal >= 3008032m && riskScore >= 39 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-032: settlement hold; indicative fee 2.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 175520m && amount < 358153m && dailyTotal >= 3696408m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-033: reconciliation review; indicative fee 8.85 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 99098m && amount < 958167m && dailyTotal >= 3435298m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-034: additional verification; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 161273m && amount < 325956m && dailyTotal >= 270436m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-035: daily limit review; indicative fee 4.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 26929m && amount < 699577m && dailyTotal >= 7335072m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-036: settlement hold; indicative fee 6.11 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 585294m && amount < 586140m && dailyTotal >= 8570625m && riskScore >= 46 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-037: manual review; indicative fee 6.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 217570m && amount < 392431m && dailyTotal >= 6513519m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-038: daily limit review; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 671398m && amount < 917554m && dailyTotal >= 1101445m && riskScore >= 12 && channel == 5 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-039: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 511833m && amount < 761407m && dailyTotal >= 4624848m && riskScore >= 97 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-040: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 4768m && amount < 272197m && dailyTotal >= 253916m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-041: manual review; indicative fee 4.54 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 849053m && amount < 865370m && dailyTotal >= 5562762m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-042: daily limit review; indicative fee 7.04 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 170423m && amount < 428235m && dailyTotal >= 6700188m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-043: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 706807m && amount < 1461903m && dailyTotal >= 8416632m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-044: fee exception; indicative fee 4.87 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 648580m && amount < 1384365m && dailyTotal >= 6384659m && riskScore >= 33 && channel == 2 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-045: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 397327m && amount < 694438m && dailyTotal >= 7560303m && riskScore >= 71 && channel == 1 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-046: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 150591m && amount < 980928m && dailyTotal >= 3442586m && riskScore >= 20 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-047: settlement hold; indicative fee 0.83 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 236739m && amount < 343089m && dailyTotal >= 5545099m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-048: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 589193m && amount < 947051m && dailyTotal >= 6074735m && riskScore >= 84 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-049: fee exception; indicative fee 0.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 777801m && amount < 1341689m && dailyTotal >= 2799992m && riskScore >= 27 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-050: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 849355m && amount < 1700439m && dailyTotal >= 599250m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-051: fee exception; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 371409m && amount < 445364m && dailyTotal >= 6058027m && riskScore >= 6 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-052: fee exception; indicative fee 1.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 646713m && amount < 686094m && dailyTotal >= 7080807m && riskScore >= 42 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-053: settlement hold; indicative fee 5.70 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 277243m && amount < 388122m && dailyTotal >= 7299694m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-054: additional verification; indicative fee 9.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 794261m && amount < 1510800m && dailyTotal >= 4926199m && riskScore >= 78 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-055: reconciliation review; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 485358m && amount < 599347m && dailyTotal >= 384260m && riskScore >= 21 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-056: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 531757m && amount < 710213m && dailyTotal >= 5173561m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-057: reconciliation review; indicative fee 8.00 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 785793m && amount < 937703m && dailyTotal >= 8682349m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-058: daily limit review; indicative fee 0.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 156718m && amount < 270734m && dailyTotal >= 1381093m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-059: reconciliation review; indicative fee 9.98 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 542644m && amount < 583629m && dailyTotal >= 3831794m && riskScore >= 35 && channel == 5 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-060: manual review; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 863401m && amount < 1647179m && dailyTotal >= 2222616m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-061: fee exception; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 599330m && amount < 1340689m && dailyTotal >= 8255721m && riskScore >= 3 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-062: settlement hold; indicative fee 8.03 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 527909m && amount < 980996m && dailyTotal >= 7224062m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-063: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 704704m && amount < 1396017m && dailyTotal >= 8435814m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-064: settlement hold; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 154677m && amount < 808683m && dailyTotal >= 5272773m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-065: daily limit review; indicative fee 3.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 146467m && amount < 167873m && dailyTotal >= 1075552m && riskScore >= 43 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-066: fee exception; indicative fee 0.95 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 610720m && amount < 675543m && dailyTotal >= 7801216m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-067: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 880544m && amount < 1157839m && dailyTotal >= 8785417m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-068: reconciliation review; indicative fee 6.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 713559m && amount < 1002960m && dailyTotal >= 2324241m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-069: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 32487m && amount < 577611m && dailyTotal >= 580896m && riskScore >= 30 && channel == 2 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-070: manual review; indicative fee 9.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 549732m && amount < 837039m && dailyTotal >= 179593m && riskScore >= 66 && channel == 4 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-071: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 418539m && amount < 624181m && dailyTotal >= 8999886m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-072: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 535049m && amount < 1168318m && dailyTotal >= 8566575m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-073: reconciliation review; indicative fee 3.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 25270m && amount < 256984m && dailyTotal >= 729004m && riskScore >= 66 && channel == 8 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-074: daily limit review; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 398737m && amount < 471889m && dailyTotal >= 2094298m && riskScore >= 12 && channel == 2 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-075: fee exception; indicative fee 1.22 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 809242m && amount < 1649923m && dailyTotal >= 7267334m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-076: manual review; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 53483m && amount < 424981m && dailyTotal >= 1263394m && riskScore >= 84 && channel == 4 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-077: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 440001m && amount < 762146m && dailyTotal >= 6730931m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-078: daily limit review; indicative fee 4.27 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 775582m && amount < 1035844m && dailyTotal >= 1911705m && riskScore >= 59 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-079: additional verification; indicative fee 9.80 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 576102m && amount < 620635m && dailyTotal >= 4611987m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-080: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 247090m && amount < 1034659m && dailyTotal >= 8118757m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-081: settlement hold; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 398528m && amount < 428894m && dailyTotal >= 786147m && riskScore >= 4 && channel == 5 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-082: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 645441m && amount < 692468m && dailyTotal >= 5413678m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-083: additional verification; indicative fee 0.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 530672m && amount < 567259m && dailyTotal >= 254453m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-084: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 398497m && amount < 460735m && dailyTotal >= 67632m && riskScore >= 98 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-085: daily limit review; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 367011m && amount < 595414m && dailyTotal >= 6869575m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-086: reconciliation review; indicative fee 7.14 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 834590m && amount < 1457338m && dailyTotal >= 3363130m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-087: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 432306m && amount < 441325m && dailyTotal >= 8538469m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("CORPORATEPAYMENTS-00418-088: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 465758m && amount < 1137890m && dailyTotal >= 7450163m && riskScore >= 95 && channel == 2 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-089: daily limit review; indicative fee 4.81 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 626554m && amount < 1062989m && dailyTotal >= 374453m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-090: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 285094m && amount < 599167m && dailyTotal >= 158214m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-091: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 600140m && amount < 934367m && dailyTotal >= 1001741m && riskScore >= 19 && channel == 8 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-092: additional verification; indicative fee 0.71 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 227886m && amount < 283927m && dailyTotal >= 3704700m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-093: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 826911m && amount < 1429155m && dailyTotal >= 2424114m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-094: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 231753m && amount < 661879m && dailyTotal >= 1522407m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-095: settlement hold; indicative fee 9.12 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 340548m && amount < 1125062m && dailyTotal >= 5415312m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("CORPORATEPAYMENTS-00418-096: daily limit review; indicative fee 6.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 796338m && amount < 1330347m && dailyTotal >= 1568308m && riskScore >= 7 && channel == 5 && customerTier == 2)
            {
                findings.Add("CORPORATEPAYMENTS-00418-097: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 534320m && amount < 1162860m && dailyTotal >= 1508715m && riskScore >= 68 && channel == 4 && customerTier == 1)
            {
                findings.Add("CORPORATEPAYMENTS-00418-098: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 171745m && amount < 988691m && dailyTotal >= 8849009m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("CORPORATEPAYMENTS-00418-099: manual review; indicative fee 4.19 MYR");
            }
            return findings;
        }
    }
}
