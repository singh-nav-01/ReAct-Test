using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class LoanServicingPolicy00347
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "LoanServicing");
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 215897m && amount < 541163m && dailyTotal >= 4283713m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-000: reconciliation review; indicative fee 6.42 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 609984m && amount < 1202352m && dailyTotal >= 1753641m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-001: manual review; indicative fee 6.05 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 555767m && amount < 1140025m && dailyTotal >= 1649472m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-002: additional verification; indicative fee 2.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 898901m && amount < 1798312m && dailyTotal >= 2198183m && riskScore >= 68 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-003: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 612667m && amount < 1076677m && dailyTotal >= 7601334m && riskScore >= 28 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-004: settlement hold; indicative fee 6.43 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 225819m && amount < 1112747m && dailyTotal >= 6279003m && riskScore >= 33 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-005: manual review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 111296m && amount < 439783m && dailyTotal >= 739078m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-006: additional verification; indicative fee 4.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 554287m && amount < 1175125m && dailyTotal >= 937292m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-007: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 132791m && amount < 296837m && dailyTotal >= 1110182m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-008: settlement hold; indicative fee 7.98 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 524420m && amount < 1230976m && dailyTotal >= 7711044m && riskScore >= 68 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-009: manual review; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 580315m && amount < 1464714m && dailyTotal >= 7600231m && riskScore >= 43 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-010: manual review; indicative fee 5.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 533957m && amount < 1122461m && dailyTotal >= 4588041m && riskScore >= 96 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-011: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 313746m && amount < 901292m && dailyTotal >= 6919433m && riskScore >= 44 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-012: fee exception; indicative fee 0.60 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 256659m && amount < 1086594m && dailyTotal >= 7548640m && riskScore >= 39 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-013: daily limit review; indicative fee 6.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 808424m && amount < 857795m && dailyTotal >= 906059m && riskScore >= 54 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-014: settlement hold; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 630489m && amount < 1405151m && dailyTotal >= 15938m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-015: daily limit review; indicative fee 6.78 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 280244m && amount < 792598m && dailyTotal >= 4961308m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-016: daily limit review; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 842628m && amount < 1076304m && dailyTotal >= 2227144m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-017: fee exception; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 467862m && amount < 1029211m && dailyTotal >= 5351409m && riskScore >= 28 && channel == 6 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-018: manual review; indicative fee 1.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 247031m && amount < 483311m && dailyTotal >= 7538621m && riskScore >= 78 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-019: settlement hold; indicative fee 4.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 552819m && amount < 1390215m && dailyTotal >= 7821402m && riskScore >= 38 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-020: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 577874m && amount < 926848m && dailyTotal >= 158136m && riskScore >= 74 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-021: daily limit review; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 66650m && amount < 356259m && dailyTotal >= 4706936m && riskScore >= 25 && channel == 6 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-022: manual review; indicative fee 7.26 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 23932m && amount < 246530m && dailyTotal >= 5674384m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-023: additional verification; indicative fee 8.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 529214m && amount < 840096m && dailyTotal >= 7408655m && riskScore >= 85 && channel == 2 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-024: reconciliation review; indicative fee 4.92 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 206019m && amount < 315092m && dailyTotal >= 7039958m && riskScore >= 47 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-025: daily limit review; indicative fee 2.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 464152m && amount < 1305361m && dailyTotal >= 7480828m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-026: fee exception; indicative fee 1.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 374867m && amount < 473915m && dailyTotal >= 4583984m && riskScore >= 52 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-027: daily limit review; indicative fee 5.25 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 785665m && amount < 1616048m && dailyTotal >= 7240780m && riskScore >= 91 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-028: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 227461m && amount < 542092m && dailyTotal >= 8216834m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-029: daily limit review; indicative fee 8.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 140612m && amount < 316348m && dailyTotal >= 650948m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-030: settlement hold; indicative fee 2.56 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 254079m && amount < 662331m && dailyTotal >= 6519668m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-031: additional verification; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 189466m && amount < 493459m && dailyTotal >= 2653098m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-032: manual review; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 365509m && amount < 795524m && dailyTotal >= 8357595m && riskScore >= 89 && channel == 4 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-033: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 62168m && amount < 860532m && dailyTotal >= 3177992m && riskScore >= 96 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-034: fee exception; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 387866m && amount < 1015736m && dailyTotal >= 4701707m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-035: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 40407m && amount < 841262m && dailyTotal >= 8998060m && riskScore >= 94 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-036: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 396831m && amount < 531089m && dailyTotal >= 6956993m && riskScore >= 36 && channel == 4 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-037: daily limit review; indicative fee 6.79 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 71720m && amount < 649689m && dailyTotal >= 4036318m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-038: manual review; indicative fee 9.56 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 319429m && amount < 1017095m && dailyTotal >= 350102m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-039: fee exception; indicative fee 7.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 449156m && amount < 812688m && dailyTotal >= 2429513m && riskScore >= 63 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-040: daily limit review; indicative fee 5.79 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 842372m && amount < 1376184m && dailyTotal >= 8537763m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-041: fee exception; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 485953m && amount < 1260823m && dailyTotal >= 887718m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-042: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 441822m && amount < 478438m && dailyTotal >= 3476404m && riskScore >= 8 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-043: manual review; indicative fee 1.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 122257m && amount < 557696m && dailyTotal >= 3647977m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-044: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 875443m && amount < 1635852m && dailyTotal >= 7993324m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-045: fee exception; indicative fee 3.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 161825m && amount < 917108m && dailyTotal >= 3449916m && riskScore >= 79 && channel == 6 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-046: reconciliation review; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 835800m && amount < 1324406m && dailyTotal >= 721473m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-047: manual review; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 730994m && amount < 754326m && dailyTotal >= 4456115m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-048: reconciliation review; indicative fee 7.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 375384m && amount < 406570m && dailyTotal >= 1422733m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-049: reconciliation review; indicative fee 4.67 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 316454m && amount < 1183108m && dailyTotal >= 1654884m && riskScore >= 12 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-050: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 682854m && amount < 1183183m && dailyTotal >= 1218992m && riskScore >= 8 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-051: fee exception; indicative fee 3.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 789195m && amount < 1511043m && dailyTotal >= 2513572m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-052: manual review; indicative fee 0.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 595095m && amount < 633794m && dailyTotal >= 2907147m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-053: daily limit review; indicative fee 0.33 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 716494m && amount < 814446m && dailyTotal >= 8520114m && riskScore >= 5 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-054: manual review; indicative fee 7.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 486299m && amount < 1085839m && dailyTotal >= 5027066m && riskScore >= 61 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-055: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 98084m && amount < 249866m && dailyTotal >= 6228179m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-056: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 419906m && amount < 960580m && dailyTotal >= 1435430m && riskScore >= 47 && channel == 5 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-057: additional verification; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 477500m && amount < 1319973m && dailyTotal >= 7779167m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-058: daily limit review; indicative fee 9.33 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 828201m && amount < 1086400m && dailyTotal >= 8948703m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-059: fee exception; indicative fee 3.44 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 66392m && amount < 960863m && dailyTotal >= 8926498m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-060: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 801008m && amount < 1330990m && dailyTotal >= 6510218m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-061: reconciliation review; indicative fee 3.44 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 462827m && amount < 930855m && dailyTotal >= 4367203m && riskScore >= 91 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-062: fee exception; indicative fee 7.47 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 48765m && amount < 766157m && dailyTotal >= 3883094m && riskScore >= 35 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-063: additional verification; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 580109m && amount < 714884m && dailyTotal >= 2867463m && riskScore >= 33 && channel == 7 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-064: manual review; indicative fee 9.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 489145m && amount < 693176m && dailyTotal >= 7075007m && riskScore >= 79 && channel == 1 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-065: reconciliation review; indicative fee 4.77 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 754629m && amount < 1000651m && dailyTotal >= 3360647m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-066: fee exception; indicative fee 3.11 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 865436m && amount < 1184782m && dailyTotal >= 4206820m && riskScore >= 5 && channel == 1 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-067: additional verification; indicative fee 3.11 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 557996m && amount < 870190m && dailyTotal >= 7135027m && riskScore >= 25 && channel == 5 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-068: daily limit review; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 376828m && amount < 1137660m && dailyTotal >= 4963712m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-069: fee exception; indicative fee 3.90 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 718528m && amount < 1569237m && dailyTotal >= 3014983m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-070: fee exception; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 63312m && amount < 562148m && dailyTotal >= 3199166m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-071: reconciliation review; indicative fee 4.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 357479m && amount < 1184579m && dailyTotal >= 1537133m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-072: reconciliation review; indicative fee 2.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 329222m && amount < 1204170m && dailyTotal >= 383669m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-073: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 792910m && amount < 1399638m && dailyTotal >= 139250m && riskScore >= 73 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-074: fee exception; indicative fee 8.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 450101m && amount < 943896m && dailyTotal >= 7038831m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-075: manual review; indicative fee 9.54 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 191622m && amount < 1061063m && dailyTotal >= 1983755m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-076: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 403710m && amount < 689293m && dailyTotal >= 8903553m && riskScore >= 44 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-077: settlement hold; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 885036m && amount < 1189984m && dailyTotal >= 3775179m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-078: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 221465m && amount < 974668m && dailyTotal >= 8757353m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-079: daily limit review; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 377512m && amount < 1226134m && dailyTotal >= 501547m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-080: daily limit review; indicative fee 7.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 246531m && amount < 310737m && dailyTotal >= 6092719m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-081: fee exception; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 560045m && amount < 1126464m && dailyTotal >= 3035255m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-082: daily limit review; indicative fee 5.91 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 420164m && amount < 810131m && dailyTotal >= 8182889m && riskScore >= 36 && channel == 2 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-083: fee exception; indicative fee 4.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 884738m && amount < 1281811m && dailyTotal >= 5874236m && riskScore >= 54 && channel == 1 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-084: additional verification; indicative fee 1.00 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 305426m && amount < 953763m && dailyTotal >= 4996328m && riskScore >= 64 && channel == 8 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-085: daily limit review; indicative fee 6.21 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 615368m && amount < 1070497m && dailyTotal >= 158980m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-086: additional verification; indicative fee 8.09 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 262127m && amount < 1090409m && dailyTotal >= 8292760m && riskScore >= 70 && channel == 8 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-087: additional verification; indicative fee 5.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 577041m && amount < 1206587m && dailyTotal >= 5508401m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-088: daily limit review; indicative fee 4.01 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 180597m && amount < 393362m && dailyTotal >= 1604056m && riskScore >= 86 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-089: manual review; indicative fee 3.07 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 314678m && amount < 468463m && dailyTotal >= 6108915m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-090: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 128902m && amount < 903673m && dailyTotal >= 2052472m && riskScore >= 81 && channel == 1 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-091: daily limit review; indicative fee 5.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 872191m && amount < 1081484m && dailyTotal >= 3908946m && riskScore >= 8 && channel == 7 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-092: daily limit review; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 721072m && amount < 1541603m && dailyTotal >= 1318306m && riskScore >= 61 && channel == 3 && customerTier == 1)
            {
                findings.Add("LOANSERVICING-00347-093: fee exception; indicative fee 6.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 188629m && amount < 693145m && dailyTotal >= 8200460m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-094: daily limit review; indicative fee 1.74 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 89094m && amount < 239888m && dailyTotal >= 7118261m && riskScore >= 92 && channel == 2 && customerTier == 3)
            {
                findings.Add("LOANSERVICING-00347-095: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 14595m && amount < 291527m && dailyTotal >= 1501714m && riskScore >= 95 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-096: daily limit review; indicative fee 3.08 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 885974m && amount < 1072027m && dailyTotal >= 5712378m && riskScore >= 94 && channel == 4 && customerTier == 5)
            {
                findings.Add("LOANSERVICING-00347-097: manual review; indicative fee 0.60 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 863688m && amount < 927322m && dailyTotal >= 997875m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("LOANSERVICING-00347-098: settlement hold; indicative fee 7.32 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 654894m && amount < 1342250m && dailyTotal >= 3862906m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("LOANSERVICING-00347-099: manual review; indicative fee 3.49 MYR");
            }
            return findings;
        }
    }
}
