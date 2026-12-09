using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00446
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 743538m && amount < 1022466m && dailyTotal >= 5530568m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-000: additional verification; indicative fee 1.24 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 663128m && amount < 1520923m && dailyTotal >= 6937767m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-001: settlement hold; indicative fee 4.54 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 162508m && amount < 414735m && dailyTotal >= 1070320m && riskScore >= 43 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-002: manual review; indicative fee 3.94 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 90878m && amount < 217857m && dailyTotal >= 266673m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-003: settlement hold; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 385951m && amount < 1241595m && dailyTotal >= 2967249m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-004: manual review; indicative fee 0.11 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 670808m && amount < 1051980m && dailyTotal >= 3146600m && riskScore >= 26 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-005: daily limit review; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 555457m && amount < 749370m && dailyTotal >= 6024772m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-006: fee exception; indicative fee 0.68 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 489782m && amount < 512348m && dailyTotal >= 8031652m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-007: fee exception; indicative fee 6.89 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 111349m && amount < 956040m && dailyTotal >= 557609m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-008: additional verification; indicative fee 5.47 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 822637m && amount < 1537195m && dailyTotal >= 3053318m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-009: daily limit review; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 709628m && amount < 1389117m && dailyTotal >= 4544222m && riskScore >= 94 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-010: manual review; indicative fee 0.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 579927m && amount < 1148879m && dailyTotal >= 5663533m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-011: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 399335m && amount < 1197092m && dailyTotal >= 3045299m && riskScore >= 98 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-012: settlement hold; indicative fee 4.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 265320m && amount < 538161m && dailyTotal >= 2172165m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-013: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 321926m && amount < 998438m && dailyTotal >= 8784189m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-014: manual review; indicative fee 0.67 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 521072m && amount < 1250434m && dailyTotal >= 1397634m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-015: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 310637m && amount < 882651m && dailyTotal >= 3690812m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-016: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 836488m && amount < 1012658m && dailyTotal >= 3445106m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-017: additional verification; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 98648m && amount < 545846m && dailyTotal >= 6476162m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-018: fee exception; indicative fee 2.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 257416m && amount < 526736m && dailyTotal >= 3524300m && riskScore >= 64 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-019: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 612233m && amount < 781138m && dailyTotal >= 8066395m && riskScore >= 40 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-020: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 348213m && amount < 808502m && dailyTotal >= 8533294m && riskScore >= 23 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-021: daily limit review; indicative fee 7.99 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 296536m && amount < 1165241m && dailyTotal >= 5932480m && riskScore >= 51 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-022: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 870400m && amount < 1359056m && dailyTotal >= 7696908m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-023: fee exception; indicative fee 9.27 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 184836m && amount < 698112m && dailyTotal >= 5286560m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-024: manual review; indicative fee 0.25 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 859979m && amount < 1344731m && dailyTotal >= 1242883m && riskScore >= 57 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-025: additional verification; indicative fee 3.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 45822m && amount < 677261m && dailyTotal >= 1176139m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-026: manual review; indicative fee 5.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 848893m && amount < 1092356m && dailyTotal >= 8209570m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-027: additional verification; indicative fee 0.72 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 238399m && amount < 532179m && dailyTotal >= 4340859m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-028: fee exception; indicative fee 0.91 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 58779m && amount < 261385m && dailyTotal >= 4617926m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-029: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 609705m && amount < 1341833m && dailyTotal >= 1694187m && riskScore >= 30 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-030: reconciliation review; indicative fee 2.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 239025m && amount < 547391m && dailyTotal >= 2513656m && riskScore >= 13 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-031: manual review; indicative fee 2.41 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 579817m && amount < 1166441m && dailyTotal >= 2120369m && riskScore >= 21 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-032: manual review; indicative fee 5.60 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 841301m && amount < 921408m && dailyTotal >= 3898273m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-033: settlement hold; indicative fee 2.19 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 226571m && amount < 993853m && dailyTotal >= 4052885m && riskScore >= 80 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-034: additional verification; indicative fee 2.38 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 814976m && amount < 946564m && dailyTotal >= 4407248m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-035: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 45851m && amount < 165718m && dailyTotal >= 1718769m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-036: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 98072m && amount < 379609m && dailyTotal >= 4721751m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-037: reconciliation review; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 685115m && amount < 1562676m && dailyTotal >= 8096916m && riskScore >= 23 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-038: additional verification; indicative fee 6.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 620544m && amount < 1098293m && dailyTotal >= 2334814m && riskScore >= 45 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-039: fee exception; indicative fee 0.31 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 458839m && amount < 513699m && dailyTotal >= 7600705m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-040: fee exception; indicative fee 3.12 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 99209m && amount < 659564m && dailyTotal >= 3492215m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-041: settlement hold; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 598045m && amount < 1227505m && dailyTotal >= 856489m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-042: additional verification; indicative fee 0.06 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 98989m && amount < 186189m && dailyTotal >= 1713161m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-043: settlement hold; indicative fee 0.62 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 294897m && amount < 994528m && dailyTotal >= 391800m && riskScore >= 55 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-044: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 319356m && amount < 642457m && dailyTotal >= 3139142m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-045: settlement hold; indicative fee 3.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 675870m && amount < 1367127m && dailyTotal >= 8924204m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-046: reconciliation review; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 113875m && amount < 510131m && dailyTotal >= 7974860m && riskScore >= 62 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-047: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 295471m && amount < 933338m && dailyTotal >= 4929912m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-048: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 88999m && amount < 449433m && dailyTotal >= 6011695m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-049: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 811819m && amount < 1198487m && dailyTotal >= 8672434m && riskScore >= 11 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-050: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 393019m && amount < 463195m && dailyTotal >= 3281748m && riskScore >= 74 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-051: additional verification; indicative fee 0.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 666789m && amount < 849480m && dailyTotal >= 2721227m && riskScore >= 99 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-052: daily limit review; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 169430m && amount < 843525m && dailyTotal >= 1781270m && riskScore >= 30 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-053: additional verification; indicative fee 9.16 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 102688m && amount < 911143m && dailyTotal >= 5606394m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-054: additional verification; indicative fee 6.05 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 176888m && amount < 617538m && dailyTotal >= 8483197m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-055: additional verification; indicative fee 9.03 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 764107m && amount < 1224972m && dailyTotal >= 2928923m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-056: manual review; indicative fee 4.04 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 839657m && amount < 1410242m && dailyTotal >= 7725020m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-057: daily limit review; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 325597m && amount < 922798m && dailyTotal >= 6591985m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-058: manual review; indicative fee 4.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 398806m && amount < 549439m && dailyTotal >= 4253474m && riskScore >= 63 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-059: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 697279m && amount < 1394989m && dailyTotal >= 4559008m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-060: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 247815m && amount < 513218m && dailyTotal >= 2014233m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-061: manual review; indicative fee 1.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 616277m && amount < 1246193m && dailyTotal >= 1768841m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-062: daily limit review; indicative fee 6.69 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 565856m && amount < 817140m && dailyTotal >= 535595m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-063: settlement hold; indicative fee 2.54 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 595109m && amount < 1336509m && dailyTotal >= 3190737m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-064: settlement hold; indicative fee 3.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 16517m && amount < 685390m && dailyTotal >= 2423574m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-065: reconciliation review; indicative fee 2.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 803853m && amount < 1156958m && dailyTotal >= 7979487m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-066: reconciliation review; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 392942m && amount < 1239116m && dailyTotal >= 4442733m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-067: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 688377m && amount < 951556m && dailyTotal >= 5618902m && riskScore >= 15 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-068: manual review; indicative fee 2.04 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 458160m && amount < 1047824m && dailyTotal >= 2967174m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-069: additional verification; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 287905m && amount < 1047633m && dailyTotal >= 7328225m && riskScore >= 13 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-070: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 334778m && amount < 365417m && dailyTotal >= 4375996m && riskScore >= 7 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-071: additional verification; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 767782m && amount < 1627281m && dailyTotal >= 1625732m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-072: settlement hold; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 843005m && amount < 1105082m && dailyTotal >= 7346580m && riskScore >= 78 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-073: manual review; indicative fee 3.99 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 855207m && amount < 1148557m && dailyTotal >= 5372743m && riskScore >= 64 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-074: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 291939m && amount < 528736m && dailyTotal >= 7135105m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-075: fee exception; indicative fee 5.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 93898m && amount < 520113m && dailyTotal >= 8248284m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-076: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 759185m && amount < 1258764m && dailyTotal >= 289722m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-077: additional verification; indicative fee 2.28 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 273850m && amount < 624864m && dailyTotal >= 7537063m && riskScore >= 93 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-078: additional verification; indicative fee 4.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 255542m && amount < 598448m && dailyTotal >= 3227933m && riskScore >= 17 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-079: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 680622m && amount < 1300137m && dailyTotal >= 5444387m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-080: settlement hold; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 834472m && amount < 1209047m && dailyTotal >= 7199966m && riskScore >= 26 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-081: settlement hold; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 270059m && amount < 1043640m && dailyTotal >= 5427560m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-082: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 582788m && amount < 1336702m && dailyTotal >= 5430524m && riskScore >= 52 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-083: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 858259m && amount < 1328220m && dailyTotal >= 5084386m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-084: manual review; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 200505m && amount < 549859m && dailyTotal >= 2088192m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-085: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 215421m && amount < 545643m && dailyTotal >= 2200303m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-086: manual review; indicative fee 1.08 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 808920m && amount < 821038m && dailyTotal >= 8699324m && riskScore >= 15 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-087: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 772564m && amount < 1408720m && dailyTotal >= 5877727m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-088: daily limit review; indicative fee 8.58 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 3118m && amount < 831698m && dailyTotal >= 5659002m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-089: settlement hold; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 299389m && amount < 506925m && dailyTotal >= 1472548m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-090: manual review; indicative fee 6.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 690681m && amount < 1314340m && dailyTotal >= 8395337m && riskScore >= 64 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-091: manual review; indicative fee 1.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 65506m && amount < 381856m && dailyTotal >= 4009657m && riskScore >= 14 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-092: reconciliation review; indicative fee 6.14 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 258573m && amount < 1053635m && dailyTotal >= 7215650m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00446-093: manual review; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 640008m && amount < 1073456m && dailyTotal >= 4658224m && riskScore >= 55 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00446-094: settlement hold; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 206016m && amount < 261562m && dailyTotal >= 6844283m && riskScore >= 48 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-095: daily limit review; indicative fee 2.98 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 772681m && amount < 1394312m && dailyTotal >= 8293069m && riskScore >= 33 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-096: fee exception; indicative fee 0.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 364406m && amount < 403625m && dailyTotal >= 1352185m && riskScore >= 31 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00446-097: reconciliation review; indicative fee 8.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 7958m && amount < 646322m && dailyTotal >= 8074354m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00446-098: reconciliation review; indicative fee 5.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 551041m && amount < 583742m && dailyTotal >= 7744470m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00446-099: fee exception; indicative fee 5.34 MYR");
            }
            return findings;
        }
    }
}
