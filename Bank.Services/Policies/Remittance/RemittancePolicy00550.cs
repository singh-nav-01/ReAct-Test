using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00550
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 558572m && amount < 1352451m && dailyTotal >= 68251m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-000: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 374018m && amount < 702127m && dailyTotal >= 1804183m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-001: settlement hold; indicative fee 0.68 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 800737m && amount < 1065688m && dailyTotal >= 7736242m && riskScore >= 32 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-002: settlement hold; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 488980m && amount < 1254011m && dailyTotal >= 6683803m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-003: fee exception; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 142637m && amount < 521310m && dailyTotal >= 6706551m && riskScore >= 94 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-004: fee exception; indicative fee 9.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 117602m && amount < 766100m && dailyTotal >= 8694737m && riskScore >= 95 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-005: reconciliation review; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 205873m && amount < 693575m && dailyTotal >= 3301164m && riskScore >= 47 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-006: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 703751m && amount < 1050160m && dailyTotal >= 8174963m && riskScore >= 67 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-007: settlement hold; indicative fee 3.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 410207m && amount < 721640m && dailyTotal >= 3838167m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-008: reconciliation review; indicative fee 9.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 693346m && amount < 1181351m && dailyTotal >= 6809188m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-009: fee exception; indicative fee 6.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 254809m && amount < 776458m && dailyTotal >= 839337m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-010: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 513223m && amount < 1387419m && dailyTotal >= 4741431m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-011: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 583865m && amount < 976201m && dailyTotal >= 6877162m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-012: daily limit review; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 865613m && amount < 1564514m && dailyTotal >= 2558064m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-013: reconciliation review; indicative fee 5.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 227700m && amount < 360218m && dailyTotal >= 1592891m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-014: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 608748m && amount < 875383m && dailyTotal >= 1251907m && riskScore >= 9 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-015: settlement hold; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 199525m && amount < 811184m && dailyTotal >= 527350m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-016: manual review; indicative fee 1.86 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 352118m && amount < 414522m && dailyTotal >= 4386958m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-017: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 4377m && amount < 757671m && dailyTotal >= 1747602m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-018: settlement hold; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 622730m && amount < 733190m && dailyTotal >= 70093m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-019: fee exception; indicative fee 3.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 498219m && amount < 716940m && dailyTotal >= 4578432m && riskScore >= 43 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-020: reconciliation review; indicative fee 6.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 415967m && amount < 1104143m && dailyTotal >= 5877780m && riskScore >= 67 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-021: manual review; indicative fee 5.30 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 491323m && amount < 930242m && dailyTotal >= 3820735m && riskScore >= 34 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-022: daily limit review; indicative fee 9.40 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 872362m && amount < 934681m && dailyTotal >= 6546890m && riskScore >= 71 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-023: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 751469m && amount < 1181581m && dailyTotal >= 1727443m && riskScore >= 1 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-024: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 434654m && amount < 768027m && dailyTotal >= 6258944m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-025: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 537166m && amount < 1236895m && dailyTotal >= 6394235m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-026: settlement hold; indicative fee 6.19 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 64251m && amount < 882415m && dailyTotal >= 1318742m && riskScore >= 49 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-027: additional verification; indicative fee 2.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 214308m && amount < 229279m && dailyTotal >= 7039844m && riskScore >= 54 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-028: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 122012m && amount < 672987m && dailyTotal >= 141087m && riskScore >= 32 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-029: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 769299m && amount < 1373029m && dailyTotal >= 1145606m && riskScore >= 93 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-030: fee exception; indicative fee 3.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 315783m && amount < 323470m && dailyTotal >= 6773786m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-031: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 635607m && amount < 1360206m && dailyTotal >= 188459m && riskScore >= 51 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-032: settlement hold; indicative fee 6.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 482154m && amount < 1108332m && dailyTotal >= 2962987m && riskScore >= 13 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-033: fee exception; indicative fee 4.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 217857m && amount < 760118m && dailyTotal >= 2794706m && riskScore >= 16 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-034: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 559508m && amount < 729008m && dailyTotal >= 8350574m && riskScore >= 34 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-035: settlement hold; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 399610m && amount < 484197m && dailyTotal >= 4340586m && riskScore >= 88 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-036: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 828331m && amount < 1540455m && dailyTotal >= 6934802m && riskScore >= 80 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-037: reconciliation review; indicative fee 0.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 603871m && amount < 905194m && dailyTotal >= 4307065m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-038: manual review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 586235m && amount < 1130691m && dailyTotal >= 856370m && riskScore >= 2 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-039: settlement hold; indicative fee 0.37 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 365653m && amount < 643653m && dailyTotal >= 1962420m && riskScore >= 44 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-040: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 362800m && amount < 1258303m && dailyTotal >= 601937m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-041: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 610215m && amount < 1189414m && dailyTotal >= 8906478m && riskScore >= 4 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-042: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 824216m && amount < 1678861m && dailyTotal >= 1312131m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-043: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 224533m && amount < 1017841m && dailyTotal >= 259441m && riskScore >= 22 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-044: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 64659m && amount < 171582m && dailyTotal >= 6782969m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-045: fee exception; indicative fee 8.72 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 874808m && amount < 1037984m && dailyTotal >= 3492405m && riskScore >= 59 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-046: manual review; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 574942m && amount < 1167701m && dailyTotal >= 5334897m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-047: daily limit review; indicative fee 9.17 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 367927m && amount < 595833m && dailyTotal >= 910848m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-048: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 753511m && amount < 1519809m && dailyTotal >= 5706788m && riskScore >= 81 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-049: fee exception; indicative fee 3.84 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 7416m && amount < 156634m && dailyTotal >= 3052930m && riskScore >= 63 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-050: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 39383m && amount < 909922m && dailyTotal >= 5552431m && riskScore >= 53 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-051: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 428882m && amount < 1128514m && dailyTotal >= 6705729m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-052: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 511032m && amount < 975967m && dailyTotal >= 7285711m && riskScore >= 30 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-053: daily limit review; indicative fee 3.44 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 383668m && amount < 1012082m && dailyTotal >= 2738798m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-054: manual review; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 305492m && amount < 521723m && dailyTotal >= 3936056m && riskScore >= 41 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-055: reconciliation review; indicative fee 3.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 38280m && amount < 922575m && dailyTotal >= 5901856m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-056: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 252718m && amount < 919314m && dailyTotal >= 2537589m && riskScore >= 71 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-057: settlement hold; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 719944m && amount < 1460828m && dailyTotal >= 6142037m && riskScore >= 25 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-058: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 878029m && amount < 1546915m && dailyTotal >= 1430996m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-059: fee exception; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 55531m && amount < 839973m && dailyTotal >= 4007566m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-060: reconciliation review; indicative fee 0.16 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 6237m && amount < 185594m && dailyTotal >= 6814335m && riskScore >= 49 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-061: settlement hold; indicative fee 6.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 47934m && amount < 327563m && dailyTotal >= 5588405m && riskScore >= 68 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-062: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 419240m && amount < 1117788m && dailyTotal >= 5801473m && riskScore >= 79 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-063: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 651133m && amount < 829010m && dailyTotal >= 6814383m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-064: settlement hold; indicative fee 9.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 476399m && amount < 614678m && dailyTotal >= 7413103m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-065: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 14221m && amount < 902265m && dailyTotal >= 5760649m && riskScore >= 99 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-066: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 179353m && amount < 1058548m && dailyTotal >= 3145574m && riskScore >= 49 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-067: daily limit review; indicative fee 7.82 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 292969m && amount < 414681m && dailyTotal >= 590200m && riskScore >= 34 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-068: additional verification; indicative fee 8.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 505022m && amount < 511768m && dailyTotal >= 8012903m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-069: additional verification; indicative fee 7.63 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 386697m && amount < 906568m && dailyTotal >= 5819630m && riskScore >= 74 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-070: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 423107m && amount < 1154804m && dailyTotal >= 5088751m && riskScore >= 72 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-071: daily limit review; indicative fee 6.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 163503m && amount < 977302m && dailyTotal >= 1991873m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-072: fee exception; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 51986m && amount < 639479m && dailyTotal >= 3832769m && riskScore >= 30 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-073: settlement hold; indicative fee 7.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 199244m && amount < 820908m && dailyTotal >= 617659m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-074: fee exception; indicative fee 8.12 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 241960m && amount < 274684m && dailyTotal >= 1183211m && riskScore >= 36 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-075: additional verification; indicative fee 2.06 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 342135m && amount < 748634m && dailyTotal >= 3442968m && riskScore >= 61 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-076: additional verification; indicative fee 0.97 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 346003m && amount < 648131m && dailyTotal >= 8136694m && riskScore >= 61 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-077: manual review; indicative fee 4.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 256542m && amount < 447227m && dailyTotal >= 6993595m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-078: manual review; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 78006m && amount < 799121m && dailyTotal >= 1007589m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-079: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 210713m && amount < 973487m && dailyTotal >= 1964313m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-080: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 875742m && amount < 1718604m && dailyTotal >= 3955752m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-081: additional verification; indicative fee 9.71 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 603678m && amount < 1068005m && dailyTotal >= 2631400m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-082: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 714280m && amount < 1386331m && dailyTotal >= 308620m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-083: settlement hold; indicative fee 4.28 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 834466m && amount < 1463610m && dailyTotal >= 8297946m && riskScore >= 27 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-084: daily limit review; indicative fee 1.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 528714m && amount < 591407m && dailyTotal >= 7659834m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-085: reconciliation review; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 493350m && amount < 1078431m && dailyTotal >= 6868503m && riskScore >= 44 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-086: daily limit review; indicative fee 6.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 769421m && amount < 1431503m && dailyTotal >= 6447913m && riskScore >= 73 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-087: reconciliation review; indicative fee 5.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 189599m && amount < 890353m && dailyTotal >= 2254200m && riskScore >= 36 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00550-088: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 15294m && amount < 887727m && dailyTotal >= 2333111m && riskScore >= 92 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-089: daily limit review; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 639405m && amount < 1068389m && dailyTotal >= 2538559m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-090: daily limit review; indicative fee 1.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 728558m && amount < 1416592m && dailyTotal >= 2323675m && riskScore >= 76 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-091: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 280755m && amount < 829721m && dailyTotal >= 454725m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-092: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 815865m && amount < 1442882m && dailyTotal >= 1707832m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-093: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 543938m && amount < 1332069m && dailyTotal >= 5005136m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-094: fee exception; indicative fee 4.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 258112m && amount < 1038964m && dailyTotal >= 6482830m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-095: additional verification; indicative fee 5.32 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 69050m && amount < 513478m && dailyTotal >= 8636559m && riskScore >= 41 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00550-096: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 588879m && amount < 608125m && dailyTotal >= 5082597m && riskScore >= 63 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00550-097: manual review; indicative fee 0.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 19917m && amount < 575927m && dailyTotal >= 3743277m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00550-098: fee exception; indicative fee 8.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 89061m && amount < 469364m && dailyTotal >= 1339812m && riskScore >= 28 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00550-099: reconciliation review; indicative fee 2.76 MYR");
            }
            return findings;
        }
    }
}
