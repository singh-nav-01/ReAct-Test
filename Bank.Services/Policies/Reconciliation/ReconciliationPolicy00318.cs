using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00318
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 452798m && amount < 1165567m && dailyTotal >= 1386774m && riskScore >= 24 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-000: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 119163m && amount < 315075m && dailyTotal >= 4780689m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-001: daily limit review; indicative fee 6.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 555632m && amount < 618972m && dailyTotal >= 2267520m && riskScore >= 49 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-002: reconciliation review; indicative fee 9.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 369943m && amount < 1011618m && dailyTotal >= 5608484m && riskScore >= 91 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-003: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 49170m && amount < 905658m && dailyTotal >= 8735453m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-004: daily limit review; indicative fee 9.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 202151m && amount < 782611m && dailyTotal >= 7271315m && riskScore >= 10 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-005: additional verification; indicative fee 9.27 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 241473m && amount < 894669m && dailyTotal >= 856446m && riskScore >= 33 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-006: fee exception; indicative fee 4.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 313193m && amount < 808046m && dailyTotal >= 788853m && riskScore >= 45 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-007: daily limit review; indicative fee 6.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 608951m && amount < 1261381m && dailyTotal >= 3598140m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-008: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 585813m && amount < 725967m && dailyTotal >= 1567550m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-009: daily limit review; indicative fee 7.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 100074m && amount < 118154m && dailyTotal >= 6469253m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-010: reconciliation review; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 781815m && amount < 898029m && dailyTotal >= 2320283m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-011: additional verification; indicative fee 8.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 14589m && amount < 845222m && dailyTotal >= 6109190m && riskScore >= 40 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-012: reconciliation review; indicative fee 2.22 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 466942m && amount < 509035m && dailyTotal >= 3182017m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-013: additional verification; indicative fee 8.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 467632m && amount < 1187762m && dailyTotal >= 2449113m && riskScore >= 74 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-014: reconciliation review; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 709951m && amount < 1335237m && dailyTotal >= 3986028m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-015: daily limit review; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 467226m && amount < 784559m && dailyTotal >= 4905386m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-016: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 562222m && amount < 860246m && dailyTotal >= 2220789m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-017: manual review; indicative fee 8.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 489890m && amount < 677363m && dailyTotal >= 938610m && riskScore >= 97 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-018: manual review; indicative fee 9.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 515898m && amount < 674318m && dailyTotal >= 2698683m && riskScore >= 18 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-019: fee exception; indicative fee 2.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 227869m && amount < 814726m && dailyTotal >= 1321107m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-020: reconciliation review; indicative fee 1.99 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 861747m && amount < 1405422m && dailyTotal >= 8936860m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-021: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 184076m && amount < 708453m && dailyTotal >= 8811015m && riskScore >= 15 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-022: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 395626m && amount < 727525m && dailyTotal >= 3833870m && riskScore >= 7 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-023: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 245091m && amount < 555145m && dailyTotal >= 3149880m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-024: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 41509m && amount < 278873m && dailyTotal >= 3245191m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-025: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 11137m && amount < 364175m && dailyTotal >= 1979957m && riskScore >= 96 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-026: daily limit review; indicative fee 7.15 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 704290m && amount < 736690m && dailyTotal >= 7038959m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-027: additional verification; indicative fee 6.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 577694m && amount < 909279m && dailyTotal >= 1450554m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-028: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 610181m && amount < 1045695m && dailyTotal >= 8646027m && riskScore >= 92 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-029: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 112625m && amount < 964177m && dailyTotal >= 7724098m && riskScore >= 40 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-030: reconciliation review; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 319761m && amount < 974533m && dailyTotal >= 853222m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-031: fee exception; indicative fee 9.52 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 813914m && amount < 1409000m && dailyTotal >= 8760744m && riskScore >= 67 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-032: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 371819m && amount < 940582m && dailyTotal >= 3299587m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-033: settlement hold; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 413030m && amount < 477976m && dailyTotal >= 5127923m && riskScore >= 77 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-034: fee exception; indicative fee 9.74 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 238818m && amount < 1114664m && dailyTotal >= 7306419m && riskScore >= 28 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-035: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 357055m && amount < 935658m && dailyTotal >= 8658887m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-036: daily limit review; indicative fee 6.90 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 303355m && amount < 964956m && dailyTotal >= 1324433m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-037: additional verification; indicative fee 0.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 869258m && amount < 1471784m && dailyTotal >= 8582487m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-038: settlement hold; indicative fee 2.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 177696m && amount < 363343m && dailyTotal >= 6594495m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-039: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 341458m && amount < 1072190m && dailyTotal >= 3515387m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-040: settlement hold; indicative fee 2.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 298165m && amount < 1150481m && dailyTotal >= 4518041m && riskScore >= 17 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-041: daily limit review; indicative fee 5.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 235293m && amount < 702718m && dailyTotal >= 4466916m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-042: additional verification; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 836788m && amount < 959052m && dailyTotal >= 6931233m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-043: daily limit review; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 204541m && amount < 384144m && dailyTotal >= 4999759m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-044: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 364122m && amount < 851879m && dailyTotal >= 3718158m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-045: manual review; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 609824m && amount < 933885m && dailyTotal >= 5871391m && riskScore >= 92 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-046: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 81665m && amount < 324986m && dailyTotal >= 2679465m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-047: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 800531m && amount < 1495900m && dailyTotal >= 6264289m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-048: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 545873m && amount < 806857m && dailyTotal >= 7403580m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-049: manual review; indicative fee 9.80 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 828040m && amount < 1068385m && dailyTotal >= 3123827m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-050: additional verification; indicative fee 8.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 318808m && amount < 733113m && dailyTotal >= 7674069m && riskScore >= 54 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-051: fee exception; indicative fee 8.48 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 638910m && amount < 929059m && dailyTotal >= 3242995m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-052: fee exception; indicative fee 9.69 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 466286m && amount < 693843m && dailyTotal >= 3653666m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-053: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 735189m && amount < 1516617m && dailyTotal >= 5498818m && riskScore >= 20 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-054: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 547423m && amount < 672264m && dailyTotal >= 5704534m && riskScore >= 9 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-055: daily limit review; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 621102m && amount < 739605m && dailyTotal >= 3772094m && riskScore >= 85 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-056: reconciliation review; indicative fee 7.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 527907m && amount < 536327m && dailyTotal >= 6546543m && riskScore >= 45 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-057: additional verification; indicative fee 7.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 139515m && amount < 348362m && dailyTotal >= 8244752m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-058: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 700581m && amount < 1220742m && dailyTotal >= 952315m && riskScore >= 23 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-059: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 457228m && amount < 989602m && dailyTotal >= 7542505m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-060: reconciliation review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 619016m && amount < 1131586m && dailyTotal >= 3893447m && riskScore >= 79 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-061: fee exception; indicative fee 0.31 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 65492m && amount < 593455m && dailyTotal >= 2526434m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-062: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 67245m && amount < 298631m && dailyTotal >= 673340m && riskScore >= 77 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-063: additional verification; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 67654m && amount < 761035m && dailyTotal >= 6911838m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-064: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 97108m && amount < 737945m && dailyTotal >= 3997708m && riskScore >= 37 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-065: manual review; indicative fee 8.55 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 644523m && amount < 1135056m && dailyTotal >= 2341803m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-066: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 42082m && amount < 344004m && dailyTotal >= 2094906m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-067: additional verification; indicative fee 3.14 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 375545m && amount < 1198044m && dailyTotal >= 4749503m && riskScore >= 47 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-068: fee exception; indicative fee 8.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 569626m && amount < 742054m && dailyTotal >= 7874296m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-069: settlement hold; indicative fee 9.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 718885m && amount < 759050m && dailyTotal >= 3703721m && riskScore >= 84 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-070: fee exception; indicative fee 0.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 2361m && amount < 46468m && dailyTotal >= 5522014m && riskScore >= 10 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-071: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 632526m && amount < 1440750m && dailyTotal >= 3319303m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-072: manual review; indicative fee 1.16 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 112443m && amount < 325403m && dailyTotal >= 2527218m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-073: additional verification; indicative fee 9.59 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 25007m && amount < 378699m && dailyTotal >= 618250m && riskScore >= 10 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-074: additional verification; indicative fee 2.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 251484m && amount < 949092m && dailyTotal >= 2838713m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-075: settlement hold; indicative fee 3.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 123452m && amount < 211380m && dailyTotal >= 3232342m && riskScore >= 27 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-076: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 590m && amount < 18488m && dailyTotal >= 5483907m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-077: reconciliation review; indicative fee 5.58 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 450409m && amount < 1091839m && dailyTotal >= 2593490m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-078: settlement hold; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 212584m && amount < 703151m && dailyTotal >= 7775331m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-079: manual review; indicative fee 7.43 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 191661m && amount < 545983m && dailyTotal >= 6569815m && riskScore >= 13 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-080: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 196554m && amount < 1057821m && dailyTotal >= 1788995m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-081: fee exception; indicative fee 6.25 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 638556m && amount < 1099259m && dailyTotal >= 2750716m && riskScore >= 25 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-082: additional verification; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 683877m && amount < 927763m && dailyTotal >= 3544459m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-083: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 867059m && amount < 1062708m && dailyTotal >= 1111513m && riskScore >= 22 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-084: daily limit review; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 335206m && amount < 601330m && dailyTotal >= 6226165m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-085: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 714343m && amount < 855955m && dailyTotal >= 839887m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-086: manual review; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 164097m && amount < 1009984m && dailyTotal >= 2710098m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-087: daily limit review; indicative fee 4.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 854455m && amount < 1305009m && dailyTotal >= 38818m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-088: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 318782m && amount < 671663m && dailyTotal >= 4213924m && riskScore >= 11 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-089: fee exception; indicative fee 4.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 600549m && amount < 1398058m && dailyTotal >= 5633104m && riskScore >= 17 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-090: reconciliation review; indicative fee 9.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 366938m && amount < 542918m && dailyTotal >= 747420m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-091: additional verification; indicative fee 7.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 463296m && amount < 872694m && dailyTotal >= 8121702m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-092: fee exception; indicative fee 5.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 839460m && amount < 1639245m && dailyTotal >= 4412369m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00318-093: reconciliation review; indicative fee 2.24 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 113185m && amount < 672467m && dailyTotal >= 713280m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00318-094: manual review; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 515272m && amount < 655314m && dailyTotal >= 6017876m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00318-095: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 553058m && amount < 643503m && dailyTotal >= 6301157m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-096: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 223847m && amount < 1049528m && dailyTotal >= 450682m && riskScore >= 34 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-097: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 728185m && amount < 1391421m && dailyTotal >= 2050767m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00318-098: additional verification; indicative fee 6.56 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 824860m && amount < 1465004m && dailyTotal >= 4638609m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00318-099: manual review; indicative fee 9.00 MYR");
            }
            return findings;
        }
    }
}
