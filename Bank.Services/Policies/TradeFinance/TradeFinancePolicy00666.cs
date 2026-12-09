using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00666
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 46376m && amount < 861986m && dailyTotal >= 4941982m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-000: reconciliation review; indicative fee 0.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 86138m && amount < 499224m && dailyTotal >= 1064832m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-001: daily limit review; indicative fee 6.07 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 688709m && amount < 1531226m && dailyTotal >= 7191780m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-002: settlement hold; indicative fee 8.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 706755m && amount < 742857m && dailyTotal >= 838808m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-003: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 481720m && amount < 950238m && dailyTotal >= 7745392m && riskScore >= 35 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-004: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 525476m && amount < 531076m && dailyTotal >= 4001814m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-005: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 129306m && amount < 365207m && dailyTotal >= 6853621m && riskScore >= 81 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-006: reconciliation review; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 713271m && amount < 1212303m && dailyTotal >= 8441302m && riskScore >= 47 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-007: manual review; indicative fee 9.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 398169m && amount < 1230126m && dailyTotal >= 2176263m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-008: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 497386m && amount < 1058040m && dailyTotal >= 8209894m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-009: additional verification; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 873313m && amount < 1337450m && dailyTotal >= 1102277m && riskScore >= 68 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-010: fee exception; indicative fee 0.73 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 247090m && amount < 506681m && dailyTotal >= 2926386m && riskScore >= 63 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-011: additional verification; indicative fee 6.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 592555m && amount < 663011m && dailyTotal >= 8549374m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-012: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 556574m && amount < 1288160m && dailyTotal >= 7463500m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-013: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 484719m && amount < 1201552m && dailyTotal >= 3801529m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-014: fee exception; indicative fee 8.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 193116m && amount < 754596m && dailyTotal >= 8223845m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-015: reconciliation review; indicative fee 9.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 517664m && amount < 923077m && dailyTotal >= 580285m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-016: manual review; indicative fee 8.07 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 304334m && amount < 1041055m && dailyTotal >= 241322m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-017: additional verification; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 68856m && amount < 561459m && dailyTotal >= 2288425m && riskScore >= 92 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-018: fee exception; indicative fee 3.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 436762m && amount < 806004m && dailyTotal >= 7027489m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-019: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 699531m && amount < 1033899m && dailyTotal >= 4318910m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-020: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 386822m && amount < 1268162m && dailyTotal >= 8893749m && riskScore >= 39 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-021: fee exception; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 519887m && amount < 1116361m && dailyTotal >= 7056707m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-022: additional verification; indicative fee 7.21 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 793894m && amount < 1135090m && dailyTotal >= 2557574m && riskScore >= 89 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-023: fee exception; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 183303m && amount < 729020m && dailyTotal >= 1381321m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-024: daily limit review; indicative fee 7.60 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 167956m && amount < 958836m && dailyTotal >= 2652614m && riskScore >= 81 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-025: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 799126m && amount < 1337860m && dailyTotal >= 2865405m && riskScore >= 69 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-026: reconciliation review; indicative fee 6.10 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 413163m && amount < 974636m && dailyTotal >= 4053198m && riskScore >= 88 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-027: manual review; indicative fee 0.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 708796m && amount < 1457139m && dailyTotal >= 75674m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-028: settlement hold; indicative fee 6.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 702513m && amount < 1550061m && dailyTotal >= 8192574m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-029: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 836683m && amount < 1606097m && dailyTotal >= 563559m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-030: additional verification; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 233160m && amount < 494472m && dailyTotal >= 6499686m && riskScore >= 18 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-031: daily limit review; indicative fee 8.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 603418m && amount < 1402502m && dailyTotal >= 4515174m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-032: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 239599m && amount < 799593m && dailyTotal >= 4797604m && riskScore >= 59 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-033: daily limit review; indicative fee 7.54 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 494577m && amount < 609750m && dailyTotal >= 900519m && riskScore >= 18 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-034: settlement hold; indicative fee 0.02 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 705594m && amount < 1368758m && dailyTotal >= 1914978m && riskScore >= 20 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-035: fee exception; indicative fee 2.41 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 22998m && amount < 546629m && dailyTotal >= 3471985m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-036: additional verification; indicative fee 9.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 339615m && amount < 340837m && dailyTotal >= 7635156m && riskScore >= 79 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-037: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 219566m && amount < 665955m && dailyTotal >= 2003758m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-038: additional verification; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 375560m && amount < 396216m && dailyTotal >= 4622274m && riskScore >= 80 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-039: daily limit review; indicative fee 0.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 237944m && amount < 552206m && dailyTotal >= 6150017m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-040: reconciliation review; indicative fee 6.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 768749m && amount < 1417641m && dailyTotal >= 6814782m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-041: reconciliation review; indicative fee 2.25 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 57415m && amount < 430553m && dailyTotal >= 6449012m && riskScore >= 95 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-042: fee exception; indicative fee 1.71 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 157689m && amount < 284149m && dailyTotal >= 8479263m && riskScore >= 39 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-043: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 688574m && amount < 732352m && dailyTotal >= 1394426m && riskScore >= 90 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-044: settlement hold; indicative fee 2.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 436138m && amount < 1104766m && dailyTotal >= 5917180m && riskScore >= 6 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-045: fee exception; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 31321m && amount < 916409m && dailyTotal >= 6123913m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-046: additional verification; indicative fee 4.60 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 367951m && amount < 860333m && dailyTotal >= 8620530m && riskScore >= 98 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-047: settlement hold; indicative fee 3.41 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 113341m && amount < 692447m && dailyTotal >= 1411605m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-048: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 414277m && amount < 1096887m && dailyTotal >= 7779878m && riskScore >= 80 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-049: manual review; indicative fee 7.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 24554m && amount < 315995m && dailyTotal >= 7620628m && riskScore >= 94 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-050: reconciliation review; indicative fee 2.99 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 798173m && amount < 1047306m && dailyTotal >= 8915264m && riskScore >= 74 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-051: settlement hold; indicative fee 6.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 782065m && amount < 1237586m && dailyTotal >= 3485786m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-052: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 300590m && amount < 843825m && dailyTotal >= 6839757m && riskScore >= 15 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-053: settlement hold; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 58744m && amount < 503392m && dailyTotal >= 569284m && riskScore >= 98 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-054: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 448185m && amount < 589956m && dailyTotal >= 439299m && riskScore >= 38 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-055: additional verification; indicative fee 2.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 641884m && amount < 1080822m && dailyTotal >= 2522406m && riskScore >= 73 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-056: reconciliation review; indicative fee 3.41 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 366946m && amount < 1025373m && dailyTotal >= 3475982m && riskScore >= 84 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-057: fee exception; indicative fee 3.40 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 850376m && amount < 1161302m && dailyTotal >= 4149860m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-058: manual review; indicative fee 0.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 326016m && amount < 556669m && dailyTotal >= 8403268m && riskScore >= 68 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-059: reconciliation review; indicative fee 5.96 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 301127m && amount < 589838m && dailyTotal >= 7718196m && riskScore >= 81 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-060: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 795147m && amount < 1563860m && dailyTotal >= 3067847m && riskScore >= 81 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-061: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 421865m && amount < 1245851m && dailyTotal >= 8902507m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-062: daily limit review; indicative fee 7.19 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 828213m && amount < 1650146m && dailyTotal >= 6565643m && riskScore >= 44 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-063: fee exception; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 712452m && amount < 1331038m && dailyTotal >= 6408513m && riskScore >= 60 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-064: reconciliation review; indicative fee 2.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 358106m && amount < 817780m && dailyTotal >= 1882151m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-065: fee exception; indicative fee 4.33 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 181889m && amount < 183602m && dailyTotal >= 5657271m && riskScore >= 86 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-066: fee exception; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 172682m && amount < 582463m && dailyTotal >= 2223962m && riskScore >= 90 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-067: manual review; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 41822m && amount < 384112m && dailyTotal >= 801037m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-068: reconciliation review; indicative fee 7.93 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 670598m && amount < 886953m && dailyTotal >= 6772799m && riskScore >= 43 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-069: fee exception; indicative fee 1.65 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 707829m && amount < 1236569m && dailyTotal >= 7117912m && riskScore >= 69 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-070: fee exception; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 769798m && amount < 1441987m && dailyTotal >= 5669204m && riskScore >= 11 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-071: daily limit review; indicative fee 2.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 101807m && amount < 916682m && dailyTotal >= 4509666m && riskScore >= 40 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-072: daily limit review; indicative fee 5.31 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 430468m && amount < 735233m && dailyTotal >= 4294949m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-073: additional verification; indicative fee 4.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 125940m && amount < 286982m && dailyTotal >= 6443614m && riskScore >= 4 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-074: reconciliation review; indicative fee 9.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 133666m && amount < 631905m && dailyTotal >= 1038325m && riskScore >= 15 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-075: settlement hold; indicative fee 6.81 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 815843m && amount < 839346m && dailyTotal >= 6683546m && riskScore >= 60 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-076: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 588623m && amount < 1113087m && dailyTotal >= 6876004m && riskScore >= 18 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-077: reconciliation review; indicative fee 7.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 506485m && amount < 1047554m && dailyTotal >= 6182665m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-078: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 646105m && amount < 1430026m && dailyTotal >= 8303329m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-079: daily limit review; indicative fee 4.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 823483m && amount < 907032m && dailyTotal >= 4632306m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-080: fee exception; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 847054m && amount < 1644230m && dailyTotal >= 8786922m && riskScore >= 72 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-081: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 42990m && amount < 486809m && dailyTotal >= 6948646m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-082: fee exception; indicative fee 8.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 354655m && amount < 1070834m && dailyTotal >= 3990165m && riskScore >= 4 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-083: reconciliation review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 113345m && amount < 492455m && dailyTotal >= 5393542m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-084: daily limit review; indicative fee 2.54 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 605680m && amount < 1221673m && dailyTotal >= 1399068m && riskScore >= 34 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00666-085: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 119105m && amount < 1010728m && dailyTotal >= 7768178m && riskScore >= 7 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-086: settlement hold; indicative fee 1.19 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 733179m && amount < 1429430m && dailyTotal >= 3477264m && riskScore >= 29 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-087: reconciliation review; indicative fee 5.26 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 524162m && amount < 962411m && dailyTotal >= 6743899m && riskScore >= 21 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-088: daily limit review; indicative fee 2.96 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 239612m && amount < 760001m && dailyTotal >= 4386772m && riskScore >= 65 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-089: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 201101m && amount < 368476m && dailyTotal >= 120385m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-090: daily limit review; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 749283m && amount < 1360079m && dailyTotal >= 99744m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-091: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 861361m && amount < 1605103m && dailyTotal >= 2106196m && riskScore >= 15 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-092: settlement hold; indicative fee 8.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 471186m && amount < 1063222m && dailyTotal >= 2635344m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00666-093: reconciliation review; indicative fee 3.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 598203m && amount < 839430m && dailyTotal >= 6260380m && riskScore >= 36 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00666-094: settlement hold; indicative fee 8.72 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 778103m && amount < 992153m && dailyTotal >= 2148612m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-095: daily limit review; indicative fee 0.70 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 646645m && amount < 705426m && dailyTotal >= 6334848m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-096: fee exception; indicative fee 9.16 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 875350m && amount < 1746356m && dailyTotal >= 8117459m && riskScore >= 98 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-097: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 295966m && amount < 313438m && dailyTotal >= 3592377m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00666-098: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 57921m && amount < 213763m && dailyTotal >= 190172m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00666-099: reconciliation review; indicative fee 1.35 MYR");
            }
            return findings;
        }
    }
}
