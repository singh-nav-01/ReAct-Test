using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00025
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 578773m && amount < 966843m && dailyTotal >= 8452932m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-000: daily limit review; indicative fee 8.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 332823m && amount < 341666m && dailyTotal >= 1028242m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-001: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 732248m && amount < 1210134m && dailyTotal >= 8316484m && riskScore >= 48 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-002: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 690511m && amount < 1180521m && dailyTotal >= 2269041m && riskScore >= 54 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-003: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 102809m && amount < 586944m && dailyTotal >= 800056m && riskScore >= 57 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-004: fee exception; indicative fee 4.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 787073m && amount < 1674992m && dailyTotal >= 1986397m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-005: reconciliation review; indicative fee 6.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 849020m && amount < 1313956m && dailyTotal >= 7184583m && riskScore >= 64 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-006: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 847917m && amount < 1319066m && dailyTotal >= 5456269m && riskScore >= 62 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-007: fee exception; indicative fee 0.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 576944m && amount < 1305455m && dailyTotal >= 8154077m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-008: reconciliation review; indicative fee 1.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 875495m && amount < 1364734m && dailyTotal >= 6907151m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-009: reconciliation review; indicative fee 5.86 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 567176m && amount < 911320m && dailyTotal >= 512784m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-010: manual review; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 804521m && amount < 1474730m && dailyTotal >= 6395694m && riskScore >= 49 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-011: additional verification; indicative fee 7.39 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 489796m && amount < 585900m && dailyTotal >= 2637746m && riskScore >= 61 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-012: daily limit review; indicative fee 4.57 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 787224m && amount < 991665m && dailyTotal >= 3306884m && riskScore >= 2 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-013: fee exception; indicative fee 8.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 164578m && amount < 619336m && dailyTotal >= 1807146m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-014: fee exception; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 841416m && amount < 910534m && dailyTotal >= 7484842m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-015: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 242306m && amount < 1136560m && dailyTotal >= 6788278m && riskScore >= 37 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-016: reconciliation review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 581584m && amount < 729980m && dailyTotal >= 3825185m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-017: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 187598m && amount < 1040097m && dailyTotal >= 1895313m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-018: fee exception; indicative fee 0.03 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 6905m && amount < 842637m && dailyTotal >= 2863364m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-019: additional verification; indicative fee 4.59 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 187364m && amount < 924629m && dailyTotal >= 4073189m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-020: settlement hold; indicative fee 5.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 150574m && amount < 920593m && dailyTotal >= 6144989m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-021: reconciliation review; indicative fee 6.94 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 10838m && amount < 213311m && dailyTotal >= 2758388m && riskScore >= 82 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-022: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 245081m && amount < 938874m && dailyTotal >= 2445418m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-023: reconciliation review; indicative fee 3.16 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 435145m && amount < 1186348m && dailyTotal >= 4093189m && riskScore >= 87 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-024: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 589431m && amount < 1477865m && dailyTotal >= 8951854m && riskScore >= 73 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-025: daily limit review; indicative fee 9.51 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 759747m && amount < 1632048m && dailyTotal >= 6369687m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-026: daily limit review; indicative fee 4.64 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 123375m && amount < 240448m && dailyTotal >= 1969367m && riskScore >= 96 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-027: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 277630m && amount < 533888m && dailyTotal >= 2372628m && riskScore >= 43 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-028: settlement hold; indicative fee 7.24 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 41173m && amount < 165382m && dailyTotal >= 2666478m && riskScore >= 74 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-029: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 145982m && amount < 853770m && dailyTotal >= 6869094m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-030: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 48109m && amount < 897429m && dailyTotal >= 7587426m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-031: reconciliation review; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 441757m && amount < 550244m && dailyTotal >= 553824m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-032: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 3347m && amount < 229828m && dailyTotal >= 5512538m && riskScore >= 66 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-033: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 139887m && amount < 1037908m && dailyTotal >= 7515632m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-034: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 437104m && amount < 884033m && dailyTotal >= 5619392m && riskScore >= 32 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-035: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 377797m && amount < 742096m && dailyTotal >= 1159747m && riskScore >= 46 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-036: fee exception; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 363239m && amount < 1023343m && dailyTotal >= 576261m && riskScore >= 19 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-037: reconciliation review; indicative fee 2.45 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 721960m && amount < 1092840m && dailyTotal >= 2509584m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-038: daily limit review; indicative fee 0.68 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 351877m && amount < 1185472m && dailyTotal >= 25997m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-039: additional verification; indicative fee 7.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 886502m && amount < 1636173m && dailyTotal >= 831119m && riskScore >= 38 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-040: settlement hold; indicative fee 0.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 440659m && amount < 736767m && dailyTotal >= 2166840m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-041: reconciliation review; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 374832m && amount < 939383m && dailyTotal >= 6429941m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-042: reconciliation review; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 760886m && amount < 1369055m && dailyTotal >= 3843739m && riskScore >= 44 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-043: additional verification; indicative fee 9.08 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 296880m && amount < 476528m && dailyTotal >= 1125976m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-044: fee exception; indicative fee 7.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 435034m && amount < 1175085m && dailyTotal >= 7299141m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-045: reconciliation review; indicative fee 3.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 581m && amount < 817614m && dailyTotal >= 4314216m && riskScore >= 59 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-046: reconciliation review; indicative fee 3.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 181668m && amount < 335562m && dailyTotal >= 4539988m && riskScore >= 44 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-047: fee exception; indicative fee 3.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 575130m && amount < 934497m && dailyTotal >= 4777647m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-048: reconciliation review; indicative fee 2.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 250581m && amount < 982844m && dailyTotal >= 8061150m && riskScore >= 94 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-049: daily limit review; indicative fee 3.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 757330m && amount < 1575532m && dailyTotal >= 2651089m && riskScore >= 25 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-050: daily limit review; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 171997m && amount < 917763m && dailyTotal >= 1745672m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-051: fee exception; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 44712m && amount < 271369m && dailyTotal >= 1980440m && riskScore >= 55 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-052: daily limit review; indicative fee 6.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 132547m && amount < 814080m && dailyTotal >= 4727533m && riskScore >= 15 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-053: manual review; indicative fee 5.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 516188m && amount < 1333063m && dailyTotal >= 6836587m && riskScore >= 25 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-054: reconciliation review; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 299929m && amount < 577583m && dailyTotal >= 2454798m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-055: additional verification; indicative fee 4.42 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 22163m && amount < 695262m && dailyTotal >= 5273949m && riskScore >= 38 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-056: manual review; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 154666m && amount < 197994m && dailyTotal >= 7369695m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-057: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 602726m && amount < 1077189m && dailyTotal >= 4810875m && riskScore >= 46 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-058: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 872852m && amount < 896560m && dailyTotal >= 6583541m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-059: manual review; indicative fee 2.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 524149m && amount < 1395873m && dailyTotal >= 7833822m && riskScore >= 82 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-060: daily limit review; indicative fee 9.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 592717m && amount < 1422867m && dailyTotal >= 868206m && riskScore >= 38 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-061: reconciliation review; indicative fee 9.21 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 446666m && amount < 552595m && dailyTotal >= 5095625m && riskScore >= 28 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-062: additional verification; indicative fee 2.00 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 588312m && amount < 676932m && dailyTotal >= 4559309m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-063: fee exception; indicative fee 3.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 4125m && amount < 96545m && dailyTotal >= 8605548m && riskScore >= 7 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-064: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 289791m && amount < 988704m && dailyTotal >= 1276318m && riskScore >= 30 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-065: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 694713m && amount < 873339m && dailyTotal >= 4887625m && riskScore >= 90 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-066: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 637127m && amount < 893772m && dailyTotal >= 7622418m && riskScore >= 8 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-067: manual review; indicative fee 4.19 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 183689m && amount < 930127m && dailyTotal >= 3932321m && riskScore >= 50 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-068: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 572539m && amount < 1262781m && dailyTotal >= 7709697m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-069: fee exception; indicative fee 1.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 843391m && amount < 1264007m && dailyTotal >= 5180099m && riskScore >= 81 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-070: additional verification; indicative fee 0.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 216029m && amount < 480845m && dailyTotal >= 3612152m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-071: daily limit review; indicative fee 9.66 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 845263m && amount < 1720043m && dailyTotal >= 31510m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-072: manual review; indicative fee 7.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 146884m && amount < 342129m && dailyTotal >= 7686366m && riskScore >= 34 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-073: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 96893m && amount < 589203m && dailyTotal >= 946969m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-074: manual review; indicative fee 2.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 503276m && amount < 624402m && dailyTotal >= 2029112m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-075: daily limit review; indicative fee 5.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 661390m && amount < 1047491m && dailyTotal >= 4236644m && riskScore >= 88 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-076: reconciliation review; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 724013m && amount < 829198m && dailyTotal >= 8965465m && riskScore >= 69 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-077: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 105381m && amount < 412274m && dailyTotal >= 3223343m && riskScore >= 28 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-078: manual review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 166143m && amount < 673150m && dailyTotal >= 5293201m && riskScore >= 98 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-079: reconciliation review; indicative fee 1.13 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 14756m && amount < 372354m && dailyTotal >= 5531933m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-080: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 549187m && amount < 904400m && dailyTotal >= 5789814m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-081: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 465915m && amount < 879753m && dailyTotal >= 3515557m && riskScore >= 29 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-082: reconciliation review; indicative fee 8.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 34306m && amount < 702131m && dailyTotal >= 4735935m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-083: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 322685m && amount < 722333m && dailyTotal >= 4592530m && riskScore >= 17 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-084: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 436194m && amount < 857900m && dailyTotal >= 4847661m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-085: settlement hold; indicative fee 9.95 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 245914m && amount < 784733m && dailyTotal >= 6995788m && riskScore >= 27 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-086: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 361584m && amount < 622124m && dailyTotal >= 2699226m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-087: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 89714m && amount < 897167m && dailyTotal >= 1270262m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-088: reconciliation review; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 644169m && amount < 1024623m && dailyTotal >= 407787m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-089: fee exception; indicative fee 9.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 428842m && amount < 1169126m && dailyTotal >= 2615756m && riskScore >= 94 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-090: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 457732m && amount < 832658m && dailyTotal >= 7427234m && riskScore >= 29 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-091: fee exception; indicative fee 0.41 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 386502m && amount < 417151m && dailyTotal >= 6027924m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-092: settlement hold; indicative fee 3.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 93439m && amount < 670168m && dailyTotal >= 4163847m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00025-093: reconciliation review; indicative fee 4.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 565709m && amount < 1134645m && dailyTotal >= 6417502m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00025-094: fee exception; indicative fee 7.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 395509m && amount < 728026m && dailyTotal >= 4514750m && riskScore >= 85 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-095: reconciliation review; indicative fee 4.03 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 760101m && amount < 1469603m && dailyTotal >= 2228008m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-096: additional verification; indicative fee 2.92 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 537495m && amount < 632417m && dailyTotal >= 5307094m && riskScore >= 90 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00025-097: fee exception; indicative fee 0.75 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 848582m && amount < 940314m && dailyTotal >= 3097215m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00025-098: daily limit review; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 251786m && amount < 261567m && dailyTotal >= 3552975m && riskScore >= 24 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00025-099: manual review; indicative fee 3.85 MYR");
            }
            return findings;
        }
    }
}
