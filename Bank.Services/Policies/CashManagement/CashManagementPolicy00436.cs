using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00436
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 263570m && amount < 1158834m && dailyTotal >= 6335263m && riskScore >= 2 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-000: additional verification; indicative fee 0.79 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 766719m && amount < 1121397m && dailyTotal >= 1265580m && riskScore >= 87 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-001: daily limit review; indicative fee 8.21 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 247527m && amount < 836961m && dailyTotal >= 3284740m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-002: daily limit review; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 814766m && amount < 1090009m && dailyTotal >= 1058013m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-003: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 816701m && amount < 1403820m && dailyTotal >= 662375m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-004: reconciliation review; indicative fee 2.48 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 135907m && amount < 889326m && dailyTotal >= 3538009m && riskScore >= 88 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-005: additional verification; indicative fee 9.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 388477m && amount < 552088m && dailyTotal >= 2909638m && riskScore >= 85 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-006: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 828705m && amount < 1258094m && dailyTotal >= 7676827m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-007: additional verification; indicative fee 6.13 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 351022m && amount < 846709m && dailyTotal >= 1104399m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-008: additional verification; indicative fee 5.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 188944m && amount < 982641m && dailyTotal >= 2826442m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-009: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 627287m && amount < 1368647m && dailyTotal >= 3504516m && riskScore >= 73 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-010: reconciliation review; indicative fee 1.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 181940m && amount < 667446m && dailyTotal >= 3999567m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-011: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 35263m && amount < 874075m && dailyTotal >= 283967m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-012: fee exception; indicative fee 5.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 685230m && amount < 783003m && dailyTotal >= 53624m && riskScore >= 86 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-013: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 104624m && amount < 785709m && dailyTotal >= 274948m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-014: reconciliation review; indicative fee 7.94 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 247096m && amount < 1017978m && dailyTotal >= 6628490m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-015: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 372534m && amount < 845269m && dailyTotal >= 3407720m && riskScore >= 29 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-016: settlement hold; indicative fee 4.35 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 585624m && amount < 1288455m && dailyTotal >= 3200251m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-017: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 748511m && amount < 806849m && dailyTotal >= 8412495m && riskScore >= 79 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-018: fee exception; indicative fee 4.56 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 185550m && amount < 1026749m && dailyTotal >= 359864m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-019: fee exception; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 322227m && amount < 1039571m && dailyTotal >= 8711226m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-020: reconciliation review; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 824939m && amount < 1303405m && dailyTotal >= 6833724m && riskScore >= 22 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-021: additional verification; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 561004m && amount < 1451479m && dailyTotal >= 8125015m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-022: manual review; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 835819m && amount < 1138650m && dailyTotal >= 8960326m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-023: manual review; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 797236m && amount < 1689199m && dailyTotal >= 1141391m && riskScore >= 43 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-024: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 340909m && amount < 782028m && dailyTotal >= 5596390m && riskScore >= 7 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-025: reconciliation review; indicative fee 6.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 320733m && amount < 763970m && dailyTotal >= 5207613m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-026: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 180461m && amount < 902585m && dailyTotal >= 2715657m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-027: reconciliation review; indicative fee 2.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 850302m && amount < 1335610m && dailyTotal >= 483984m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-028: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 531942m && amount < 1075552m && dailyTotal >= 6942074m && riskScore >= 52 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-029: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 339086m && amount < 750829m && dailyTotal >= 7194733m && riskScore >= 78 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-030: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 486277m && amount < 750734m && dailyTotal >= 7173619m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-031: daily limit review; indicative fee 2.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 891596m && amount < 1264718m && dailyTotal >= 4766856m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-032: manual review; indicative fee 4.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 835413m && amount < 1252063m && dailyTotal >= 8142792m && riskScore >= 42 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-033: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 128126m && amount < 274366m && dailyTotal >= 2913057m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-034: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 616148m && amount < 675879m && dailyTotal >= 4631584m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-035: settlement hold; indicative fee 8.81 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 112761m && amount < 855717m && dailyTotal >= 1806748m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-036: manual review; indicative fee 0.44 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 513631m && amount < 1270187m && dailyTotal >= 5695094m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-037: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 560301m && amount < 691787m && dailyTotal >= 4270712m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-038: additional verification; indicative fee 6.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 204665m && amount < 465477m && dailyTotal >= 7705664m && riskScore >= 61 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-039: reconciliation review; indicative fee 1.68 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 32003m && amount < 799409m && dailyTotal >= 1996041m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-040: manual review; indicative fee 5.18 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 856023m && amount < 1164082m && dailyTotal >= 7238388m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-041: fee exception; indicative fee 9.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 412022m && amount < 1245170m && dailyTotal >= 6068952m && riskScore >= 24 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-042: reconciliation review; indicative fee 1.25 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 38109m && amount < 443626m && dailyTotal >= 563314m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-043: daily limit review; indicative fee 8.51 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 514872m && amount < 801054m && dailyTotal >= 5015842m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-044: additional verification; indicative fee 3.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 588799m && amount < 903600m && dailyTotal >= 6157870m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-045: reconciliation review; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 102066m && amount < 846757m && dailyTotal >= 3851879m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-046: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 357076m && amount < 992733m && dailyTotal >= 2973259m && riskScore >= 31 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-047: additional verification; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 563769m && amount < 602271m && dailyTotal >= 1736357m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-048: daily limit review; indicative fee 7.67 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 541240m && amount < 759883m && dailyTotal >= 7380875m && riskScore >= 52 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-049: additional verification; indicative fee 1.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 400351m && amount < 1078723m && dailyTotal >= 4769256m && riskScore >= 12 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-050: settlement hold; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 802321m && amount < 823588m && dailyTotal >= 3738023m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-051: additional verification; indicative fee 0.64 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 571380m && amount < 686349m && dailyTotal >= 3363337m && riskScore >= 33 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-052: settlement hold; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 548145m && amount < 840430m && dailyTotal >= 3835510m && riskScore >= 29 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-053: fee exception; indicative fee 7.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 591754m && amount < 692332m && dailyTotal >= 5819645m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-054: fee exception; indicative fee 4.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 242614m && amount < 378342m && dailyTotal >= 6371549m && riskScore >= 53 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-055: settlement hold; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 610915m && amount < 948999m && dailyTotal >= 1249768m && riskScore >= 57 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-056: manual review; indicative fee 6.31 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 792714m && amount < 1464065m && dailyTotal >= 2133271m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-057: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 742617m && amount < 1051289m && dailyTotal >= 5896779m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-058: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 830908m && amount < 1089098m && dailyTotal >= 8162633m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-059: fee exception; indicative fee 3.03 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 501213m && amount < 585777m && dailyTotal >= 515850m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-060: fee exception; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 303156m && amount < 522301m && dailyTotal >= 5459289m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-061: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 585209m && amount < 1256516m && dailyTotal >= 3717515m && riskScore >= 40 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-062: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 309649m && amount < 836318m && dailyTotal >= 7171914m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-063: manual review; indicative fee 9.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 189104m && amount < 837692m && dailyTotal >= 2400225m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-064: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 248023m && amount < 413160m && dailyTotal >= 7854649m && riskScore >= 97 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-065: manual review; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 485446m && amount < 925764m && dailyTotal >= 3119884m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-066: manual review; indicative fee 2.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 622585m && amount < 1184496m && dailyTotal >= 6555300m && riskScore >= 90 && channel == 2 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-067: reconciliation review; indicative fee 2.43 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 405731m && amount < 527189m && dailyTotal >= 431024m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-068: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 746351m && amount < 1030749m && dailyTotal >= 6336850m && riskScore >= 76 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-069: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 749003m && amount < 940825m && dailyTotal >= 1150179m && riskScore >= 39 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-070: reconciliation review; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 287936m && amount < 299732m && dailyTotal >= 3738937m && riskScore >= 86 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-071: reconciliation review; indicative fee 8.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 422846m && amount < 549991m && dailyTotal >= 6218425m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-072: reconciliation review; indicative fee 6.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 254031m && amount < 1081988m && dailyTotal >= 296614m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-073: settlement hold; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 452089m && amount < 901327m && dailyTotal >= 3454098m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-074: fee exception; indicative fee 4.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 434046m && amount < 698175m && dailyTotal >= 1090027m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-075: settlement hold; indicative fee 4.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 410971m && amount < 566435m && dailyTotal >= 8705244m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-076: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 155222m && amount < 407273m && dailyTotal >= 7290845m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-077: reconciliation review; indicative fee 2.38 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 546955m && amount < 978149m && dailyTotal >= 4681372m && riskScore >= 27 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-078: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 181184m && amount < 607376m && dailyTotal >= 3020709m && riskScore >= 48 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-079: manual review; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 767941m && amount < 1187558m && dailyTotal >= 7616385m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-080: settlement hold; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 767885m && amount < 1498367m && dailyTotal >= 3666529m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-081: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 138852m && amount < 854826m && dailyTotal >= 7687903m && riskScore >= 87 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-082: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 508081m && amount < 999673m && dailyTotal >= 3156964m && riskScore >= 83 && channel == 3 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-083: reconciliation review; indicative fee 2.41 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 79915m && amount < 780636m && dailyTotal >= 2675876m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00436-084: additional verification; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 616833m && amount < 1497810m && dailyTotal >= 1557381m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-085: settlement hold; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 172674m && amount < 1005286m && dailyTotal >= 3383385m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-086: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 759063m && amount < 1371104m && dailyTotal >= 5481241m && riskScore >= 34 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-087: additional verification; indicative fee 1.87 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 178055m && amount < 411670m && dailyTotal >= 6693993m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-088: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 312014m && amount < 887819m && dailyTotal >= 7498331m && riskScore >= 89 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-089: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 360164m && amount < 847052m && dailyTotal >= 5138326m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-090: daily limit review; indicative fee 8.06 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 802222m && amount < 1264580m && dailyTotal >= 2464735m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-091: fee exception; indicative fee 8.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 211132m && amount < 691107m && dailyTotal >= 3969061m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-092: daily limit review; indicative fee 9.55 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 562617m && amount < 1353129m && dailyTotal >= 1373324m && riskScore >= 88 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-093: settlement hold; indicative fee 1.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 851206m && amount < 1147688m && dailyTotal >= 3427060m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-094: settlement hold; indicative fee 8.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 79273m && amount < 303003m && dailyTotal >= 2944416m && riskScore >= 74 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-095: reconciliation review; indicative fee 4.55 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 615910m && amount < 844610m && dailyTotal >= 4367572m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00436-096: daily limit review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 271952m && amount < 929678m && dailyTotal >= 4611150m && riskScore >= 69 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00436-097: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 309727m && amount < 1085151m && dailyTotal >= 8536465m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00436-098: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 685304m && amount < 1091267m && dailyTotal >= 2591935m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00436-099: fee exception; indicative fee 2.97 MYR");
            }
            return findings;
        }
    }
}
